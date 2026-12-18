namespace CourseManagementSystem.Forms
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.btnStudentShow = new System.Windows.Forms.Button();
            this.btnCoursesShow = new System.Windows.Forms.Button();
            this.btnEnrollmentsShow = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.lblFullName = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 25F);
            this.label1.Location = new System.Drawing.Point(150, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(428, 41);
            this.label1.TabIndex = 0;
            this.label1.Text = "Course Mangement System";
            // 
            // btnStudentShow
            // 
            this.btnStudentShow.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnStudentShow.Font = new System.Drawing.Font("Tahoma", 15F);
            this.btnStudentShow.Location = new System.Drawing.Point(9, 210);
            this.btnStudentShow.Name = "btnStudentShow";
            this.btnStudentShow.Size = new System.Drawing.Size(151, 67);
            this.btnStudentShow.TabIndex = 1;
            this.btnStudentShow.Text = "Students ";
            this.btnStudentShow.UseVisualStyleBackColor = true;
            this.btnStudentShow.Click += new System.EventHandler(this.btnStudentShow_Click);
            // 
            // btnCoursesShow
            // 
            this.btnCoursesShow.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnCoursesShow.Font = new System.Drawing.Font("Tahoma", 15F);
            this.btnCoursesShow.Location = new System.Drawing.Point(194, 210);
            this.btnCoursesShow.Name = "btnCoursesShow";
            this.btnCoursesShow.Size = new System.Drawing.Size(151, 67);
            this.btnCoursesShow.TabIndex = 2;
            this.btnCoursesShow.Text = "Courses";
            this.btnCoursesShow.UseVisualStyleBackColor = true;
            this.btnCoursesShow.Click += new System.EventHandler(this.btnCoursesShow_Click);
            // 
            // btnEnrollmentsShow
            // 
            this.btnEnrollmentsShow.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnEnrollmentsShow.Font = new System.Drawing.Font("Tahoma", 15F);
            this.btnEnrollmentsShow.Location = new System.Drawing.Point(381, 210);
            this.btnEnrollmentsShow.Name = "btnEnrollmentsShow";
            this.btnEnrollmentsShow.Size = new System.Drawing.Size(151, 67);
            this.btnEnrollmentsShow.TabIndex = 3;
            this.btnEnrollmentsShow.Text = "Enrollments";
            this.btnEnrollmentsShow.UseVisualStyleBackColor = true;
            this.btnEnrollmentsShow.Click += new System.EventHandler(this.btnEnrollmentsShow_Click);
            // 
            // btnExit
            // 
            this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnExit.Font = new System.Drawing.Font("Tahoma", 15F);
            this.btnExit.Location = new System.Drawing.Point(576, 210);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(151, 67);
            this.btnExit.TabIndex = 4;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 20F);
            this.label2.Location = new System.Drawing.Point(292, 150);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(170, 33);
            this.label2.TabIndex = 5;
            this.label2.Text = "Main Menu : ";
            // 
            // lblFullName
            // 
            this.lblFullName.AutoSize = true;
            this.lblFullName.Font = new System.Drawing.Font("Tahoma", 10F);
            this.lblFullName.Location = new System.Drawing.Point(60, 85);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(0, 17);
            this.lblFullName.TabIndex = 7;
            this.lblFullName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(776, 450);
            this.Controls.Add(this.lblFullName);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnEnrollmentsShow);
            this.Controls.Add(this.btnCoursesShow);
            this.Controls.Add(this.btnStudentShow);
            this.Controls.Add(this.label1);
            this.Name = "MainForm";
            this.Text = "Main Menu";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnStudentShow;
        private System.Windows.Forms.Button btnCoursesShow;
        private System.Windows.Forms.Button btnEnrollmentsShow;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblFullName;
    }
}