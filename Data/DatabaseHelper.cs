using System;
using System.Data.SQLite;
using System.IO;

namespace CourseManagementSystem.Data
{
    
    // **** DataHelper to create the dataBase and tables *** 
    public class DatabaseHelper
    {
        public string connectionString = "Data Source =CourseManagement.db;Version=3";
        
        // ** Create DataBase Once If Not Exists ** 
        public SQLiteConnection GetConnection()
        {
            if (!File.Exists("CourseManagement.db"))
                SQLiteConnection.CreateFile("CourseManagement.db");

            var conn = new SQLiteConnection(connectionString); 
            conn.Open();
            using (var pragmaCmd = new SQLiteCommand("PRAGMA foreign_keys = ON;", conn)) 
            {
                pragmaCmd.ExecuteNonQuery();
            }
            return conn;
        }
        public void CreateTables() 
        {
            using (var conn = GetConnection()) 
            {
                string sqlStudents = @"CREATE TABLE IF NOT EXISTS Students(
                                      StudentId INTEGER PRIMARY KEY AUTOINCREMENT,
                                      FullName TEXT NOT NULL,
                                      Phone TEXT,
                                      Email TEXT UNIQUE,
                                      CreatedAt TEXT DEFAULT CURRENT_TIMESTAMP
                                      );";
                using (var com = new SQLiteCommand(sqlStudents, conn))
                {
                    com.ExecuteNonQuery();
                }
                string sqlCourses = @" CREATE TABLE IF NOT EXISTS Courses (
                                    CourseId INTEGER PRIMARY KEY AUTOINCREMENT,
                                    CourseName TEXT NOT NULL,
                                    CourseHour INTEGER NOT NULL,
                                    Price REAL NOT NULL DEFAULT 0,
                                    Description TEXT,
                                    IsActive INTEGER NOT NULL DEFAULT 1
                                    );";
                using (var com = new SQLiteCommand(sqlCourses ,conn)) 
                {
                    com.ExecuteNonQuery();
                
                }
                /*To Create Users Table To The DataBase Once , If Not Exists*/
                string sqlUsers = @"CREATE TABLE IF NOT EXISTS Users(
                                   UserId INTEGER PRIMARY KEY AUTOINCREMENT,
                                   UserName TEXT NOT NULL UNIQUE,
                                   FullName TEXT NOT NULL,
                                   Role TEXT NOT NULL,
                                   Password TEXT NOT NULL,
                                   IsActive INTEGER NOT NULL DEFAULT 1)";
                using (var com = new SQLiteCommand(sqlUsers, conn)) 
                {
                    com.ExecuteNonQuery();
                }
                string sqlEnrollment = @"CREATE TABLE IF NOT EXISTS Enrollments (
                                        EnrollmentId INTEGER PRIMARY KEY AUTOINCREMENT,
                                        StudentId INTEGER NOT NULL,
                                        CourseId INTEGER NOT NULL,
                                        EnrollmentDate TEXT NOT NULL,
                                        Status TEXT NOT NULL DEFAULT 'Active',
                                        FOREIGN KEY (StudentId) REFERENCES Students(StudentId) ON DELETE CASCADE,
                                        FOREIGN KEY (CourseId) REFERENCES Courses(CourseId) ON DELETE CASCADE,
                                        UNIQUE(StudentId, CourseId)
                                    )";
                using (var cmd = new SQLiteCommand(sqlEnrollment, conn)) 
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
