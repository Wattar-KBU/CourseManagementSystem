using CourseManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;



namespace CourseManagementSystem.Data
{
    public class StudentRepository
    {
        private readonly DatabaseHelper _dbHelper; // لن يضطر أن يتعامل مع فتح جدول البيانات سوف يعتمد كليا على DataBaseHelper
        public StudentRepository(DatabaseHelper dbHelper) 
        {
            _dbHelper = dbHelper;
        }
        //To add records to the database***
        public bool AddStudent(Student student) 
        {
            using (var conn = _dbHelper.GetConnection()) 
            {
                string sql = @"INSERT INTO Students(FullName, Phone, Email, CreatedAt)
                             VALUES(@name , @phone , @email , @createdat)";
                using (var com = new SQLiteCommand(sql, conn)) 
                {
                    com.Parameters.AddWithValue("@name", student.FullName);
                    com.Parameters.AddWithValue("@phone", student.Phone);
                    com.Parameters.AddWithValue("@email", student.Email);
                    com.Parameters.AddWithValue("@createdat", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    int rawAffected = com.ExecuteNonQuery();
                    return rawAffected>0;
                }
            }
        }
        //*** To show up all student records in database***
        public List<Student> GetAllStudent() 
        {
            List<Student> students = new List<Student>();
            using (var conn = _dbHelper.GetConnection()) 
            {
                string sql = "SELECT * FROM Students";
                using (var com = new SQLiteCommand(sql, conn))
                using (var reader = com.ExecuteReader()) 
                {
                    
                    while (reader.Read()) 
                    {
                        var student = new Student
                        {
                            StudentId = Convert.ToInt32(reader["StudentId"]),
                            FullName = reader["FullName"]?.ToString(),
                            Email = reader["Email"] == DBNull.Value ? null : reader["Email"].ToString(),
                            Phone = reader["Phone"] == DBNull.Value ? null : reader["Phone"].ToString(),
                            CreatedAt = reader["CreatedAt"] == DBNull.Value
                            ? DateTime.MinValue
                            : (DateTime.TryParse(reader["CreatedAt"].ToString(), out var dt) ? dt : DateTime.MinValue)
                        };
                        students.Add(student);
                    }
                }
            }
            return students;
        }
        public bool UpdateStudent(Student student) 
        {
            using (var conn = _dbHelper.GetConnection())
            {
                string sql = @"UPDATE Students SET FullName = @name, Phone = @phone , Email= @email
                             WHERE StudentId= @id";
                using (var com = new SQLiteCommand(sql, conn)) 
                {
                    com.Parameters.AddWithValue("@id", student.StudentId);
                    com.Parameters.AddWithValue("@name" ,student.FullName);
                    com.Parameters.AddWithValue("@phone", (object)student.Phone ?? DBNull.Value);
                    com.Parameters.AddWithValue("@email", (object)student.Email ?? DBNull.Value);
                    int rowsAffected = com.ExecuteNonQuery();
                    return rowsAffected > 0; // TO see if that record exist or not we using this 
                }
            }
        }
        public bool DeleteStudent(int studentId) 
        {
            using (var conn = _dbHelper.GetConnection())
            {
                string sql = @"DELETE FROM  Students WHERE StudentId = @id";
                using (var com = new SQLiteCommand(sql, conn)) 
                {
                    com.Parameters.AddWithValue("@id", studentId);
                    int rowsAffected = com.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        
        }
    }
}
