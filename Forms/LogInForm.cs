using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CourseManagementSystem.Data;
using CourseManagementSystem.Models;

namespace CourseManagementSystem.Forms
{
    public partial class LogInForm : Form
    {
        private readonly DatabaseHelper _dbHelper;
        private readonly UserRepository _userRepository;

        public LogInForm()
        {
            InitializeComponent();

            /* Initialize connection Between Program Layers*/
            _dbHelper = new DatabaseHelper();
            _userRepository = new UserRepository(_dbHelper);

            /*Create Tables when program runs*/
                _dbHelper.CreateTables();

            //AddUser(); //To Add one user manually when program runs
            // DeleteUser(); //To delete one user manually when program runs
        }

        //** Create Seed User only**//

        /*   public void AddUser()
           {
               User user = new User
               {
                   UserName = "admin",
                   FullName = "Muhammed vattar",
                   Role = "Manager",
                   Password = "Muhammed123@",
                   IsActive = true
               };
               _userRepository.AddUser(user);
           }
        */

        //** Delete Seed user Manually without user interaction ***
        /*
        public void DeleteUser() 
        {
            bool UserDeleted = _userRepository.DeleteUser(1);
            if (UserDeleted)
                MessageBox.Show("User deleted successfully!");
            else 
                MessageBox.Show("User not found !");
        } */

        /* Check Login details */ 
        private void btnLogIN_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            if (!ValidationData())
            {
                MessageBox.Show("Error Login!", "Error Login");
                return;
            }

            string userName = txtUserName.Text.Trim();
            string password = txtPassword.Text;

            bool isValid = _userRepository.CheckLogin(userName, password);

            if (isValid)
            {
                MessageBox.Show("Successful Entered", "Successful!" , MessageBoxButtons.OK , MessageBoxIcon.Information);
                clearInputs();
                string FullName = _userRepository.GetFullName(userName , password);
                MainForm mainForm = new MainForm();
                mainForm.FormClosed += (s, args) => this.Close();
                mainForm.Show();
                this.Hide();

            }
            else
            {
                MessageBox.Show("Invalid username or password. Please try again.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                clearInputs();
            }
        }
        /* Check Or Validate the User Inputs Before Get Connection To The DataBase */
        private bool ValidationData()
        {
            string userName = txtUserName.Text.Trim();
            string password = txtPassword.Text;
            bool isValid = true;

            if (string.IsNullOrWhiteSpace(userName))
            {
                errorProvider1.SetError(txtUserName, "Enter Valid user name!");
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                errorProvider1.SetError(txtPassword, "Enter Valid Password!");
                isValid = false;
            }

            return isValid;
        }
        /* Clear All Tool's Form  Mistakes */
        private void clearInputs()
        {
            errorProvider1.Clear();
            txtPassword.Clear();
            txtUserName.Clear();
        }
       
        private void chkBoxPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (chkBoxPassword.Checked)
            {
                txtPassword.UseSystemPasswordChar = false;

            }
            if (!chkBoxPassword.Checked)
            {
                txtPassword.UseSystemPasswordChar = true;

            }
        }
    }
}