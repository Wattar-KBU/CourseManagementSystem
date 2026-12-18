using System;

namespace CourseManagementSystem.Models
{
    // *****Repreaent Courses Table in DataBase ****
    public class Course
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public int CourseHour { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
    }
}