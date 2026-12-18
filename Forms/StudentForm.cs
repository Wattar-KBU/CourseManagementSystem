using CourseManagementSystem.Data;
using CourseManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace CourseManagementSystem.Forms
{
    public partial class StudentForm : Form
    {
        private readonly DatabaseHelper _dbHelper;
        private readonly StudentRepository _studentRepository;
        private string FullName;
        public StudentForm()
        {
            InitializeComponent();
            _dbHelper = new DatabaseHelper();
            _studentRepository = new StudentRepository(_dbHelper);
            _dbHelper.CreateTables();
            LoadStudents();
        }
        /*To Add One Record Into Students Table*/
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs(1))
            {
                MessageBox.Show("Please check the entered data.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Student student = new Student
            {
                FullName = txtFullName.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                Email = txtEmail.Text.Trim()
            };

            bool isAdded = _studentRepository.AddStudent(student);

            if (isAdded)
            {
                MessageBox.Show("Student registered successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputs();
                LoadStudents();
            }
            else
            {
                MessageBox.Show("Failed to register student.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        /*To Update Specific Record From Students Table*/
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs(0))
            {
                MessageBox.Show("Please check the entered data.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Student student = new Student
            {
                StudentId = Convert.ToInt32(txtIdUpdate.Text.Trim()),
                FullName = txtFullNameUpdate.Text.Trim(),
                Phone = txtPhoneUpdate.Text.Trim(),
                Email = txtEmailUpdate.Text.Trim()
            };

            bool isUpdated = _studentRepository.UpdateStudent(student);
            if (isUpdated)
            {
                MessageBox.Show("Student updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputs();
                LoadStudents();
            }
            else
            {
                MessageBox.Show("Failed to update student.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        /*To Enter The Row Cells Into TextBox Automatically*/
        private void dgvStudents_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            DataGridViewRow row = dgvStudents.Rows[e.RowIndex];
            string id = row.Cells["StudentId"].Value?.ToString() ?? string.Empty;
            string fullName = row.Cells["FullName"].Value?.ToString() ?? string.Empty;
            string phone = row.Cells["Phone"].Value?.ToString() ?? string.Empty;
            string email = row.Cells["Email"].Value?.ToString() ?? string.Empty;
            txtIdUpdate.Text = id;
            txtFullNameUpdate.Text = fullName;
            txtPhoneUpdate.Text = phone;
            txtEmailUpdate.Text = email;
            txtIdDelete.Text = id;

        }
        /* To Delete Specific Record From Students Table*/
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs(2))
            {
                MessageBox.Show("Please check the entered data.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool isDeleted = _studentRepository.DeleteStudent(Convert.ToInt32(txtIdDelete.Text.Trim()));
            if (isDeleted)
            {
                MessageBox.Show("Student deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputs();
                LoadStudents();
            }
            else
            {
                MessageBox.Show("Failed to delete a student.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        /*Load Students Table Into GrideView*/
        private void LoadStudents()
        {
            List<Student> students = _studentRepository.GetAllStudent();
            dgvStudents.DataSource = null;
            dgvStudents.DataSource = students;
        }
        /* To Validate Or Ensure The User Enter Valid Inputs Before Get Connection To DataBase*/ 
        private bool ValidateInputs(int number)
        {
            errorProvider1.Clear();

            if (number == 1)
            {
                bool isValid = true;
                string fullName = txtFullName.Text.Trim();
                string phone = txtPhone.Text.Trim();
                string email = txtEmail.Text.Trim();

                if (string.IsNullOrWhiteSpace(fullName))
                {
                    errorProvider1.SetError(txtFullName, "Enter a valid full name.");
                    isValid = false;
                }

                if (string.IsNullOrWhiteSpace(phone) || !phone.All(c => char.IsDigit(c) || c == '+' || c == ' '))
                {
                    errorProvider1.SetError(txtPhone, "Enter a valid phone number.");
                    isValid = false;
                }

                if (string.IsNullOrWhiteSpace(email) || !email.Contains("@") || !email.Contains("."))
                {
                    errorProvider1.SetError(txtEmail, "Enter a valid email address!");
                    isValid = false;
                }

                return isValid;
            }

            if (number == 2)
            {
                bool isValid = true;
                string id = txtIdDelete.Text.Trim();
                if (!int.TryParse(id, out int realId) || realId <= 0)
                {
                    errorProvider1.SetError(txtIdDelete, "Enter a valid id number!");
                    isValid = false;
                }
                return isValid;
            }

            if (number == 0)
            {
                bool isValid = true;
                string id = txtIdUpdate.Text.Trim();
                string fullName = txtFullNameUpdate.Text.Trim();
                string phone = txtPhoneUpdate.Text.Trim();
                string email = txtEmailUpdate.Text.Trim();

                if (!int.TryParse(id, out int realId) || realId <= 0)
                {
                    errorProvider1.SetError(txtIdUpdate, "Please enter valid id number!");
                    isValid = false;
                }

                if (string.IsNullOrWhiteSpace(fullName))
                {
                    errorProvider1.SetError(txtFullNameUpdate, "Enter valid name!");
                    isValid = false;
                }

                if (string.IsNullOrWhiteSpace(phone) || !phone.All(c => char.IsDigit(c) || c == '+' || c == ' '))
                {
                    errorProvider1.SetError(txtPhoneUpdate, "Enter valid phone number!");
                    isValid = false;
                }

                if (string.IsNullOrWhiteSpace(email) || !email.Contains("@") || !email.Contains("."))
                {
                    errorProvider1.SetError(txtEmailUpdate, "Enter valid Email address!");
                    isValid = false;
                }

                return isValid;
            }
            return false;
        }
        /* To Clear Or Clean All Tools Contents */
        private void ClearInputs()
        {
            errorProvider1.Clear();
            txtFullName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtIdDelete.Clear();
            txtIdUpdate.Clear();
            txtFullNameUpdate.Clear();
            txtPhoneUpdate.Clear();
            txtEmailUpdate.Clear();
            txtFullName.Focus();
        }
        /*To Back-Forward Main Menu*/
        private void BtnBackMenu_Click(object sender, EventArgs e)
        {
            MainForm mainForm = new MainForm(); // Here We Have Problem Shoul Fix it we have to send real name in db
            mainForm.FormClosed += (s, args) => Application.Exit();
            mainForm.Show();
            this.Hide(); // Repeat agein 

        }

     
    }
}