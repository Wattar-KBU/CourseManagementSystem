using System;

namespace CourseManagementSystem.Models
{
    // ****Represent Users Table in DataBase *****
    public class User
    {
        public int UserId { get; set; }
        public string UserName { get; set; } // Benifit to display the name of user after logging in 
        public string FullName { get; set; }
        public string Role { get; set; }
        public string Password { get; set; }
        public bool IsActive { get; set; } //To Disaple/Enable an account ميزة إحترافية

    }
}
