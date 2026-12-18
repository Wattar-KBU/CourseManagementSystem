using System;

namespace CourseManagementSystem.Models
{
    // ****** Represent Students Table in DataBase ****
    public class Student
    {
        public int StudentId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}