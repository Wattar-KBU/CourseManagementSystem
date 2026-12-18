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
    public partial class CourseForm : Form
    {
        private readonly DatabaseHelper _dbHelper;
        private readonly CourseRepository _courseRepository;

        public CourseForm()
        {
            InitializeComponent();
            _dbHelper = new DatabaseHelper();
            _courseRepository = new CourseRepository(_dbHelper);
            _dbHelper.CreateTables();
            LoadCourses();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs(1))
            {
                MessageBox.Show("Please check the entered data.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int hours = int.Parse(txtCourseHour.Text.Trim());
            decimal price = decimal.Parse(txtPrice.Text.Trim());

            Course course = new Course
            {
                CourseName = txtCourseName.Text.Trim(),
                CourseHour = hours,
                Price = price,
                Description = txtDescription.Text.Trim(),
                IsActive = chcBoxYes.Checked
            };

            bool isAdded = _courseRepository.AddCourse(course);

            if (isAdded)
            {
                MessageBox.Show("Course added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadCourses();
                ClearFields();
            }
            else
            {
                MessageBox.Show("Failed to add the course.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs(3))
            {
                MessageBox.Show("Please check the entered data.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int courseId = int.Parse(txtId.Text.Trim());
            int hours = int.Parse(txtCourseHour.Text.Trim());
            decimal price = decimal.Parse(txtPrice.Text.Trim());

            Course course = new Course
            {
                CourseId = courseId,
                CourseName = txtCourseName.Text.Trim(),
                CourseHour = hours,
                Price = price,
                Description = txtDescription.Text.Trim(),
                IsActive = chcBoxYes.Checked
            };

            bool isUpdated = _courseRepository.UpdateCourse(course);

            if (isUpdated)
            {
                MessageBox.Show("Course updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadCourses();
                ClearFields();
            }
            else
            {
                MessageBox.Show("Failed to update the course.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs(2))
            {
                MessageBox.Show("Please check the entered data.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool isDeleted = _courseRepository.DeleteCourse(Convert.ToInt32(txtId.Text.Trim()));

            if (isDeleted)
            {
                MessageBox.Show("Course deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadCourses();
                ClearFields();
            }
            else
            {
                MessageBox.Show("Failed to delete the course.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvCourses_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvCourses.Rows[e.RowIndex];

            txtId.Text = row.Cells["CourseId"].Value?.ToString() ?? string.Empty;
            txtCourseNameUpdate.Text = row.Cells["CourseName"].Value?.ToString() ?? string.Empty;
            txtCorseHourUpdate.Text = row.Cells["CourseHour"].Value?.ToString() ?? string.Empty;
            txtPriceUpdate.Text = row.Cells["Price"].Value?.ToString() ?? string.Empty;
            txtCorseDescriptionUpdate.Text = row.Cells["Description"].Value?.ToString() ?? string.Empty;

            if (row.Cells["IsActive"].Value != null && bool.TryParse(row.Cells["IsActive"].Value.ToString(), out bool isActive))
            {
                chcBoxYesUpdate.Checked = isActive;
            }
            else
            {
                chcBoxYesUpdate.Checked = false;
            }
        }

        private void LoadCourses()
        {
            List<Course> courses = _courseRepository.GetAllCourses();

            dgvCourses.DataSource = null;
            dgvCourses.DataSource = courses;
        }

        private bool ValidateInputs(int number)
        {
            errorProvider1.Clear();

            if (number == 1)
            {
                return ValidateCourseFields();
            }
            else if (number == 2)
            {
                return ValidateCourseId();
            }
            else if (number == 3)
            {
                bool isIdValid = ValidateCourseId();
                bool areFieldsValid = ValidateCourseFields();
                return isIdValid && areFieldsValid;
            }

            return false;
        }

        private bool ValidateCourseId()
        {
            string id = txtId.Text.Trim();
            if (!int.TryParse(id, out int realId) || realId <= 0)
            {
                errorProvider1.SetError(txtId, "Please enter a valid course ID greater than 0.");
                return false;
            }

            return true;
        }

        private bool ValidateCourseFields()
        {
            bool isValid = true;

            string courseName = txtCourseName.Text.Trim();
            string courseHourText = txtCourseHour.Text.Trim();
            string priceText = txtPrice.Text.Trim();

            if (string.IsNullOrWhiteSpace(courseName))
            {
                errorProvider1.SetError(txtCourseName, "Please enter the course name.");
                isValid = false;
            }

            if (!int.TryParse(courseHourText, out int hours) || hours <= 0)
            {
                errorProvider1.SetError(txtCourseHour, "Please enter a valid number of hours greater than 0.");
                isValid = false;
            }

            if (!decimal.TryParse(priceText, out decimal price) || price < 0)
            {
                errorProvider1.SetError(txtPrice, "Please enter a valid price.");
                isValid = false;
            }

            return isValid;
        }

        private void ClearFields()
        {
            txtId.Clear();
            txtCourseName.Clear();
            txtCourseHour.Clear();
            txtPrice.Clear();
            txtDescription.Clear();
            chcBoxYes.Checked = true;
            errorProvider1.Clear();
            txtCourseName.Focus();
        }

        private void btnBackMenu_Click(object sender, EventArgs e)
        {
            MainForm mainForm = new MainForm(); // Here We Have Problem Shoul Fix it we have to send real name in db
            mainForm.FormClosed += (s, args) => Application.Exit();
            mainForm.Show();
            this.Hide(); // Repeat agein 
        }
    }
}