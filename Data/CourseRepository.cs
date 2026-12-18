using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using CourseManagementSystem.Models;

namespace CourseManagementSystem.Data
{
    public class CourseRepository
    {
        private readonly DatabaseHelper _dbHelper;

        public CourseRepository(DatabaseHelper dbHelper) 
        {
            _dbHelper = dbHelper;  // لن يضطر أن يتعامل مع فتح جدول البيانات سوف يعتمد كليا على DataBaseHelper
        }
        public bool AddCourse( Course course) 
        {
            using (var conn = _dbHelper.GetConnection()) 
            {
                string sql = @"INSERT OR IGNORE INTO Courses (CourseName , CourseHour , Price , Description , IsActive)
                             VALUES(@courseName , @courseHour , @price , @description ,@isActive)";
                using (var com = new SQLiteCommand(sql, conn)) 
                {
                    com.Parameters.AddWithValue("@courseName",course.CourseName);
                    com.Parameters.AddWithValue("@courseHour", course.CourseHour);
                    com.Parameters.AddWithValue("@price",course.Price);
                    com.Parameters.AddWithValue("@description",course.Description);
                    com.Parameters.AddWithValue("@isActive", course.IsActive ? 1 : 0);
                    int rawsAffected = com.ExecuteNonQuery();
                    return rawsAffected > 0;
                }

            }
        }
        public List<Course> GetAllCourses()
        {
            List<Course> courses = new List<Course>();
            using (var conn = _dbHelper.GetConnection()) 
            {
                string sql = "SELECT * FROM Courses";
                using (var com = new SQLiteCommand(sql, conn))
                using (var reader = com.ExecuteReader()) 
                {
                    while (reader.Read()) 
                    {
                        var course = new Course
                        {
                            CourseId = reader["CourseId"] == DBNull.Value ? 0 : Convert.ToInt32(reader["CourseId"]),
                            CourseName = reader["CourseName"]?.ToString() ?? string.Empty,
                            CourseHour = reader["CourseHour"] == DBNull.Value ? 0 : Convert.ToInt32(reader["CourseHour"]),
                            Price = reader["Price"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["Price"]),
                            Description = reader["Description"]?.ToString() ?? string.Empty,
                            IsActive = reader["IsActive"] != DBNull.Value && Convert.ToInt32(reader["IsActive"]) != 0
                        };
                        courses.Add(course);
                    }
                }
            }
            return courses;
        }
        public bool DeleteCourse(int courseId) 
        {
            using (var conn = _dbHelper.GetConnection()) 
            {
                string sql = @"DELETE FROM Courses WHERE CourseId = @id";
                using (var com = new SQLiteCommand(sql, conn)) 
                {
                     com.Parameters.AddWithValue("@id", courseId);
                    int rowsAffected = com.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }
        public bool UpdateCourse(Course course)
        {
            using (var conn = _dbHelper.GetConnection())
            {
                string sql = @"UPDATE Courses
                     SET CourseName = @courseName,
                         CourseHour = @courseHour,
                         Price = @price,
                         Description = @description,
                         IsActive = @isActive
                     WHERE CourseId = @courseId";

                using (var com = new SQLiteCommand(sql, conn))
                {
                    com.Parameters.AddWithValue("@courseName", course.CourseName);
                    com.Parameters.AddWithValue("@courseHour", course.CourseHour);
                    com.Parameters.AddWithValue("@price", course.Price);
                    com.Parameters.AddWithValue("@description", course.Description);
                    com.Parameters.AddWithValue("@isActive", course.IsActive ? 1 : 0);
                    com.Parameters.AddWithValue("@courseId", course.CourseId);

                    int rowsAffected = com.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }
    }
}
