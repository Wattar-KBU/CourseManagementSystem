using CourseManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace CourseManagementSystem.Data
{
    public class UserRepository
    {
        private readonly DatabaseHelper _dbHelper;

        public UserRepository(DatabaseHelper dbHelper) 
        {
            _dbHelper = dbHelper;  
        }
         /* To Add User Manually To The User Table*/ 
        public bool  AddUser(User user) 
        {
            using (var conn = _dbHelper.GetConnection()) 
            {
                string sql = @"INSERT OR IGNORE INTO Users(UserName, FullName, Role, Password, IsActive)
                               VALUES(@userName, @fullName, @role, @password, @isActive)";
                using (var com = new SQLiteCommand(sql, conn)) 
                {
                    com.Parameters.AddWithValue("@userName",user.UserName);
                    com.Parameters.AddWithValue("@fullName", user.FullName);
                    com.Parameters.AddWithValue("@role", user.Role);
                    com.Parameters.AddWithValue("@password", user.Password);
                    com.Parameters.AddWithValue("@isActive", user.IsActive);
                    int rawsAffected = com.ExecuteNonQuery();
                    return rawsAffected > 0;
                }
            }
        }
        /* To Check Or Verify If The Entered User Name And Password Are Correct */
        public bool CheckLogin(string userName, string password)
        {
            using (var conn = _dbHelper.GetConnection()) 
            {
                string sql = @"SELECT COUNT(1) FROM Users 
                             WHERE UserName = @userName 
                             AND Password = @password 
                             AND IsActive = 1";

                using (var com = new SQLiteCommand(sql, conn))
                {
                    com.Parameters.AddWithValue("@userName", userName);
                    com.Parameters.AddWithValue("@password", password);
                    object result = com.ExecuteScalar();
                    int count = Convert.ToInt32(result);
                    return count > 0;
                }
            
            }
        }
        /*To Show Full Name Of Authinticated User*/
        public string GetFullName(string userName , string password) 
        {
            using (var conn = _dbHelper.GetConnection()) 
            {
                string SQL = @"SELECT FullName FROM Users 
                             WHERE UserName = @userName 
                             AND Password = @password 
                             AND IsActive = 1
                             LIMIT 1";
                using(var com =new  SQLiteCommand(SQL , conn))
                {
                    com.Parameters.AddWithValue("@userName",userName);
                    com.Parameters.AddWithValue("@password", password);
                    object result = com.ExecuteScalar();
                    return result?.ToString() ?? string.Empty;

                }
            }
        }
        /* To Delete User Manually From The User Table*/
        public bool DeleteUser(int userId) 
        {
            using (var conn = _dbHelper.GetConnection()) 
            {
                string sql = "DELETE FROM Users WHERE UserId = @userId";
                using (var com = new SQLiteCommand(sql, conn))
                {
                    com.Parameters.AddWithValue("@userId", userId);
                    int rawsAffected = com.ExecuteNonQuery();
                    return rawsAffected > 0;
                }
            }
            
        }
    }
}
