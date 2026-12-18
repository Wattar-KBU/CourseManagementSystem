using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CourseManagementSystem.Forms
{
    public partial class MainForm : Form
    {
        string FullName;
        public MainForm()
        {
          
            InitializeComponent();
            ShowFullName();
        }
        private void ShowFullName() 
        {
            lblFullName.Text = FullName;

        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            LogInForm loginForm = new LogInForm();
            loginForm.FormClosed += (s, args) => Application.Exit();
            loginForm.Show();
            this.Hide(); // Repeat agein 

        }

        private void btnStudentShow_Click(object sender, EventArgs e)
        {
            StudentForm studentForm = new StudentForm();
            studentForm.FormClosed += (s, args) => Application.Exit();
            studentForm.Show();
            this.Hide();

        }

        private void btnCoursesShow_Click(object sender, EventArgs e)
        {
            CourseForm courseForm = new CourseForm();
            courseForm.FormClosed += (s, args) => Application.Exit();
            courseForm.Show();
            this.Hide();
        }

        private void btnEnrollmentsShow_Click(object sender, EventArgs e)
        {
            EnrollmentForm enrollmentForm = new EnrollmentForm();
            enrollmentForm.FormClosed += (s, args) => Application.Exit();
            enrollmentForm.Show();
            this.Hide();
        }
    }
}
