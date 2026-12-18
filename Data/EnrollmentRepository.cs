using CourseManagementSystem;
using CourseManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Globalization;

namespace CourseManagementSystem.Repositories
{
    public class EnrollmentRepository
    {
        private readonly string _connectionString;
        private const string DateFormat = "yyyy-MM-dd";

        public EnrollmentRepository(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("Connection string cannot be null or empty.", nameof(connectionString));

            _connectionString = connectionString;
        }

        private SQLiteConnection CreateOpenConnection()
        {
            var conn = new SQLiteConnection(_connectionString);
            conn.Open();

            using (var pragmaCmd = new SQLiteCommand("PRAGMA foreign_keys = ON;", conn))
            {
                pragmaCmd.ExecuteNonQuery();
            }

            return conn;
        }

        public bool AddEnrollment(Enrollment enrollment, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (enrollment == null)
            {
                errorMessage = "Enrollment data cannot be null.";
                return false;
            }

            if (enrollment.StudentId <= 0)
            {
                errorMessage = "Please select a valid student.";
                return false;
            }

            if (enrollment.CourseId <= 0)
            {
                errorMessage = "Please select a valid course.";
                return false;
            }

            string status = string.IsNullOrWhiteSpace(enrollment.Statue)
                ? "Active"
                : enrollment.Statue.Trim();

            string dateText = enrollment.EnrollmentDate == default
                ? DateTime.Today.ToString(DateFormat, CultureInfo.InvariantCulture)
                : enrollment.EnrollmentDate.ToString(DateFormat, CultureInfo.InvariantCulture);

            const string sql = @"
                INSERT INTO Enrollments (StudentId, CourseId, EnrollmentDate, Status)
                VALUES (@StudentId, @CourseId, @EnrollmentDate, @Status);";

            try
            {
                using (var conn = CreateOpenConnection())
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@StudentId", enrollment.StudentId);
                    cmd.Parameters.AddWithValue("@CourseId", enrollment.CourseId);
                    cmd.Parameters.AddWithValue("@EnrollmentDate", dateText);
                    cmd.Parameters.AddWithValue("@Status", status);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SQLiteException ex)
            {
                if (IsUniqueConstraintViolation(ex))
                {
                    errorMessage = "This student is already enrolled in the selected course.";
                    return false;
                }

                if (IsForeignKeyViolation(ex))
                {
                    errorMessage = "Invalid Student ID or Course ID. Referenced record does not exist.";
                    return false;
                }

                errorMessage = "Database error while adding enrollment: " + ex.Message;
                return false;
            }
        }

        public List<Enrollment> GetAllEnrollments()
        {
            var enrollments = new List<Enrollment>();

            const string sql = @"
                SELECT EnrollmentId, StudentId, CourseId, EnrollmentDate, Status
                FROM Enrollments
                ORDER BY EnrollmentId DESC;";

            using (var conn = CreateOpenConnection())
            using (var cmd = new SQLiteCommand(sql, conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    enrollments.Add(MapEnrollment(reader));
                }
            }

            return enrollments;
        }

        public DataTable GetEnrollmentsWithDetails()
        {
            var dt = new DataTable();

            const string sql = @"
                SELECT 
                    e.EnrollmentId,
                    e.StudentId,
                    s.FullName AS StudentName,
                    e.CourseId,
                    c.CourseName,
                    e.EnrollmentDate,
                    e.Status
                FROM Enrollments e
                INNER JOIN Students s ON e.StudentId = s.StudentId
                INNER JOIN Courses c ON e.CourseId = c.CourseId
                ORDER BY e.EnrollmentId DESC;";

            using (var conn = CreateOpenConnection())
            using (var cmd = new SQLiteCommand(sql, conn))
            using (var adapter = new SQLiteDataAdapter(cmd))
            {
                adapter.Fill(dt);
            }

            return dt;
        }

        public Enrollment GetEnrollmentById(int enrollmentId)
        {
            if (enrollmentId <= 0)
                return null;

            const string sql = @"
                SELECT EnrollmentId, StudentId, CourseId, EnrollmentDate, Status
                FROM Enrollments
                WHERE EnrollmentId = @EnrollmentId
                LIMIT 1;";

            using (var conn = CreateOpenConnection())
            using (var cmd = new SQLiteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@EnrollmentId", enrollmentId);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapEnrollment(reader);
                    }
                }
            }

            return null;
        }

        public bool DeleteEnrollment(int enrollmentId, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (enrollmentId <= 0)
            {
                errorMessage = "Please select a valid enrollment record to delete.";
                return false;
            }

            const string sql = "DELETE FROM Enrollments WHERE EnrollmentId = @EnrollmentId;";

            try
            {
                using (var conn = CreateOpenConnection())
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@EnrollmentId", enrollmentId);
                    int affectedRows = cmd.ExecuteNonQuery();

                    if (affectedRows == 0)
                    {
                        errorMessage = "Enrollment record was not found.";
                        return false;
                    }

                    return true;
                }
            }
            catch (SQLiteException ex)
            {
                errorMessage = "Database error while deleting enrollment: " + ex.Message;
                return false;
            }
        }

        private static Enrollment MapEnrollment(SQLiteDataReader reader)
        {
            int enrollmentId = reader["EnrollmentId"] != DBNull.Value
                ? Convert.ToInt32(reader["EnrollmentId"])
                : 0;

            int studentId = reader["StudentId"] != DBNull.Value
                ? Convert.ToInt32(reader["StudentId"])
                : 0;

            int courseId = reader["CourseId"] != DBNull.Value
                ? Convert.ToInt32(reader["CourseId"])
                : 0;

            string dateRaw = reader["EnrollmentDate"]?.ToString() ?? string.Empty;
            if (!DateTime.TryParseExact(dateRaw, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDate) &&
                !DateTime.TryParse(dateRaw, out parsedDate))
            {
                parsedDate = DateTime.Today;
            }

            string status = reader["Status"] != DBNull.Value
                ? reader["Status"].ToString()
                : "Active";

            return new Enrollment
            {
                EnrollmentId = enrollmentId,
                StudentId = studentId,
                CourseId = courseId,
                EnrollmentDate = parsedDate,
                Statue = status
            };
        }

        private static bool IsUniqueConstraintViolation(SQLiteException ex)
        {
            return ex.ResultCode == SQLiteErrorCode.Constraint &&
                   ex.Message.IndexOf("UNIQUE", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static bool IsForeignKeyViolation(SQLiteException ex)
        {
            return ex.ResultCode == SQLiteErrorCode.Constraint &&
                   ex.Message.IndexOf("FOREIGN KEY", StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}