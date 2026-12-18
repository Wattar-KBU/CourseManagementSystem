using CourseManagementSystem.Forms;
using CourseManagementSystem.Models;
using CourseManagementSystem.Repositories;
using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace CourseManagementSystem
{
    public partial class EnrollmentForm : Form
    {
        private readonly string _connectionString;
        private readonly EnrollmentRepository _enrollmentRepository;
        private int _selectedEnrollmentId = 0;

        public EnrollmentForm() : this(GetDefaultConnectionString())
        {
        }

        public EnrollmentForm(string connectionString)
        {
            InitializeComponent();

            _connectionString = connectionString;
            _enrollmentRepository = new EnrollmentRepository(_connectionString);

            this.Load += EnrollmentForm_Load;
            dgvEnrollments.CellClick += dgvEnrollments_CellClick;
            btnAdd.Click += btnAdd_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
        }

        private static string GetDefaultConnectionString()
        {
            return "Data Source=CourseManagement.db;Version=3;";
        }

        private void EnrollmentForm_Load(object sender, EventArgs e)
        {
            ConfigureGrid();
            LoadStudents();
            LoadCourses();
            LoadStatuses();
            LoadEnrollmentsGrid();
            ClearForm();
        }

        private void ConfigureGrid()
        {
            dgvEnrollments.AutoGenerateColumns = true;
            dgvEnrollments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEnrollments.MultiSelect = false;
            dgvEnrollments.ReadOnly = true;
            dgvEnrollments.AllowUserToAddRows = false;
        }

        private void LoadStudents()
        {
            const string sql = "SELECT StudentId, FullName FROM Students ORDER BY FullName;";

            using (var conn = new SQLiteConnection(_connectionString))
            using (var cmd = new SQLiteCommand(sql, conn))
            using (var adapter = new SQLiteDataAdapter(cmd))
            {
                var dt = new DataTable();
                adapter.Fill(dt);

                cmbStudent.DataSource = dt;
                cmbStudent.DisplayMember = "FullName";
                cmbStudent.ValueMember = "StudentId";
            }
        }

        private void LoadCourses()
        {
            const string sql = "SELECT CourseId, CourseName FROM Courses ORDER BY CourseName;";

            using (var conn = new SQLiteConnection(_connectionString))
            using (var cmd = new SQLiteCommand(sql, conn))
            using (var adapter = new SQLiteDataAdapter(cmd))
            {
                var dt = new DataTable();
                adapter.Fill(dt);

                cmbCourse.DataSource = dt;
                cmbCourse.DisplayMember = "CourseName";
                cmbCourse.ValueMember = "CourseId";
            }
        }

        private void LoadStatuses()
        {
            cmbStatus.Items.Clear();
            cmbStatus.Items.AddRange(new object[] { "Active", "Completed", "Dropped" });
            cmbStatus.SelectedIndex = 0;
        }

        private void LoadEnrollmentsGrid()
        {
            try
            {
                dgvEnrollments.DataSource = _enrollmentRepository.GetEnrollmentsWithDetails();

                if (dgvEnrollments.Columns["StudentId"] != null)
                    dgvEnrollments.Columns["StudentId"].Visible = false;

                if (dgvEnrollments.Columns["CourseId"] != null)
                    dgvEnrollments.Columns["CourseId"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load enrollments: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbStudent.SelectedValue == null || cmbCourse.SelectedValue == null)
            {
                MessageBox.Show("Please select both a student and a course.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var enrollment = new Enrollment
            {
                StudentId = Convert.ToInt32(cmbStudent.SelectedValue),
                CourseId = Convert.ToInt32(cmbCourse.SelectedValue),
                EnrollmentDate = dtpEnrollmentDate.Value.Date,
                Statue = string.IsNullOrWhiteSpace(cmbStatus.Text) ? "Active" : cmbStatus.Text.Trim()
            };

            if (_enrollmentRepository.AddEnrollment(enrollment, out string errorMessage))
            {
                MessageBox.Show("Enrollment added successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadEnrollmentsGrid();
                ClearForm();
            }
            else
            {
                MessageBox.Show(errorMessage, "Enrollment Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedEnrollmentId <= 0)
            {
                MessageBox.Show("Please select an enrollment row from the table first.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                "Are you sure you want to delete this enrollment?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            if (_enrollmentRepository.DeleteEnrollment(_selectedEnrollmentId, out string errorMessage))
            {
                MessageBox.Show("Enrollment deleted successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadEnrollmentsGrid();
                ClearForm();
            }
            else
            {
                MessageBox.Show(errorMessage, "Delete Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void dgvEnrollments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvEnrollments.Rows[e.RowIndex];

            _selectedEnrollmentId = Convert.ToInt32(row.Cells["EnrollmentId"].Value);

            if (row.Cells["StudentId"].Value != DBNull.Value)
                cmbStudent.SelectedValue = Convert.ToInt32(row.Cells["StudentId"].Value);

            if (row.Cells["CourseId"].Value != DBNull.Value)
                cmbCourse.SelectedValue = Convert.ToInt32(row.Cells["CourseId"].Value);

            cmbStatus.Text = row.Cells["Status"].Value?.ToString() ?? "Active";

            if (DateTime.TryParse(row.Cells["EnrollmentDate"].Value?.ToString(), out DateTime parsedDate))
            {
                if (parsedDate >= dtpEnrollmentDate.MinDate && parsedDate <= dtpEnrollmentDate.MaxDate)
                    dtpEnrollmentDate.Value = parsedDate;
            }
        }

        private void ClearForm()
        {
            _selectedEnrollmentId = 0;

            if (cmbStudent.Items.Count > 0)
                cmbStudent.SelectedIndex = 0;

            if (cmbCourse.Items.Count > 0)
                cmbCourse.SelectedIndex = 0;

            if (DateTime.Today >= dtpEnrollmentDate.MinDate && DateTime.Today <= dtpEnrollmentDate.MaxDate)
                dtpEnrollmentDate.Value = DateTime.Today;

            if (cmbStatus.Items.Count > 0)
                cmbStatus.SelectedIndex = 0;

            dgvEnrollments.ClearSelection();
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