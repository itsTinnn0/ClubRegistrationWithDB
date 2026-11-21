namespace ClubRegistrationWithDB
{
    partial class FrmUpdateMember
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblStudentID;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.Label lblMiddleName;
        private System.Windows.Forms.Label lblAge;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.Label lblProgram;
        private System.Windows.Forms.ComboBox cboStudentID;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.TextBox txtMiddleName;
        private System.Windows.Forms.TextBox txtAge;
        private System.Windows.Forms.ComboBox cboGender;
        private System.Windows.Forms.ComboBox cboProgram;
        private System.Windows.Forms.Button btnConfirm;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblStudentID = new System.Windows.Forms.Label(); this.lblLastName = new System.Windows.Forms.Label(); this.lblFirstName = new System.Windows.Forms.Label(); this.lblMiddleName = new System.Windows.Forms.Label(); this.lblAge = new System.Windows.Forms.Label(); this.lblGender = new System.Windows.Forms.Label(); this.lblProgram = new System.Windows.Forms.Label();
            this.cboStudentID = new System.Windows.Forms.ComboBox(); this.txtLastName = new System.Windows.Forms.TextBox(); this.txtFirstName = new System.Windows.Forms.TextBox(); this.txtMiddleName = new System.Windows.Forms.TextBox(); this.txtAge = new System.Windows.Forms.TextBox(); this.cboGender = new System.Windows.Forms.ComboBox(); this.cboProgram = new System.Windows.Forms.ComboBox(); this.btnConfirm = new System.Windows.Forms.Button();
            this.SuspendLayout();
            this.lblStudentID.AutoSize = true; this.lblStudentID.Location = new System.Drawing.Point(15, 18); this.lblStudentID.Text = "Student ID:";
            this.cboStudentID.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.cboStudentID.FormattingEnabled = true; this.cboStudentID.Location = new System.Drawing.Point(15, 38); this.cboStudentID.Size = new System.Drawing.Size(210, 23); this.cboStudentID.SelectedIndexChanged += new System.EventHandler(this.cboStudentID_SelectedIndexChanged);
            this.lblLastName.AutoSize = true; this.lblLastName.Location = new System.Drawing.Point(15, 72); this.lblLastName.Text = "Last name:"; this.txtLastName.Location = new System.Drawing.Point(15, 91); this.txtLastName.Size = new System.Drawing.Size(210, 23);
            this.lblFirstName.AutoSize = true; this.lblFirstName.Location = new System.Drawing.Point(15, 122); this.lblFirstName.Text = "First Name:"; this.txtFirstName.Location = new System.Drawing.Point(15, 141); this.txtFirstName.Size = new System.Drawing.Size(210, 23);
            this.lblMiddleName.AutoSize = true; this.lblMiddleName.Location = new System.Drawing.Point(15, 172); this.lblMiddleName.Text = "Middle name:"; this.txtMiddleName.Location = new System.Drawing.Point(15, 191); this.txtMiddleName.Size = new System.Drawing.Size(210, 23);
            this.lblAge.AutoSize = true; this.lblAge.Location = new System.Drawing.Point(15, 222); this.lblAge.Text = "Age:"; this.txtAge.Location = new System.Drawing.Point(15, 241); this.txtAge.Size = new System.Drawing.Size(100, 23);
            this.lblGender.AutoSize = true; this.lblGender.Location = new System.Drawing.Point(15, 272); this.lblGender.Text = "Gender:"; this.cboGender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.cboGender.Items.AddRange(new object[] { "Male", "Female" }); this.cboGender.Location = new System.Drawing.Point(15, 291); this.cboGender.Size = new System.Drawing.Size(150, 23);
            this.lblProgram.AutoSize = true; this.lblProgram.Location = new System.Drawing.Point(15, 322); this.lblProgram.Text = "Program:"; this.cboProgram.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.cboProgram.Items.AddRange(new object[] { "BS in Computer Science", "BS in Information Technology", "BS in Information Systems", "BS in Computer Engineering", "BS in Hospitality Management" }); this.cboProgram.Location = new System.Drawing.Point(15, 341); this.cboProgram.Size = new System.Drawing.Size(240, 23);
            this.btnConfirm.Location = new System.Drawing.Point(75, 380); this.btnConfirm.Size = new System.Drawing.Size(100, 32); this.btnConfirm.Text = "Confirm"; this.btnConfirm.UseVisualStyleBackColor = true; this.btnConfirm.Click += new System.EventHandler(this.btnConfirm_Click);
            this.ClientSize = new System.Drawing.Size(275, 430); this.Controls.Add(this.lblStudentID); this.Controls.Add(this.cboStudentID); this.Controls.Add(this.lblLastName); this.Controls.Add(this.txtLastName); this.Controls.Add(this.lblFirstName); this.Controls.Add(this.txtFirstName); this.Controls.Add(this.lblMiddleName); this.Controls.Add(this.txtMiddleName); this.Controls.Add(this.lblAge); this.Controls.Add(this.txtAge); this.Controls.Add(this.lblGender); this.Controls.Add(this.cboGender); this.Controls.Add(this.lblProgram); this.Controls.Add(this.cboProgram); this.Controls.Add(this.btnConfirm); this.Name = "FrmUpdateMember"; this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent; this.Text = "FrmUpdateMember"; this.Load += new System.EventHandler(this.FrmUpdateMember_Load);
            this.ResumeLayout(false); this.PerformLayout();
        }
    }
}
