using System;
using System.Windows.Forms;

namespace ClubRegistrationWithDB
{
    public partial class FrmClubRegistration : Form
    {
        private ClubRegistrationQuery clubRegistrationQuery;
        private int ID, Age, count;
        private string FirstName, MiddleName, LastName, Gender, Program;
        private long StudentId;

        public FrmClubRegistration()
        {
            InitializeComponent();
        }

        private void FrmClubRegistration_Load(object sender, EventArgs e)
        {
            clubRegistrationQuery = new ClubRegistrationQuery();
            RefreshListOfClubMembers();
        }

        private void RefreshListOfClubMembers()
        {
            clubRegistrationQuery.DisplayList();
            dataGridView.DataSource = clubRegistrationQuery.bindingSource;
        }

        private int RegistrationID()
        {
            count++;
            return count;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            ID = clubRegistrationQuery.GetNextID();
            StudentId = Convert.ToInt64(txtStudentID.Text.Trim());
            LastName = txtLastName.Text.Trim();
            FirstName = txtFirstName.Text.Trim();
            MiddleName = txtMiddleName.Text.Trim();
            Age = Convert.ToInt32(txtAge.Text.Trim());
            Gender = cboGender.Text;
            Program = cboProgram.Text;

            clubRegistrationQuery.RegisterStudent(ID, StudentId, FirstName, MiddleName, LastName, Age, Gender, Program);
            RefreshListOfClubMembers();
            ClearInputs();
            MessageBox.Show("Student registered successfully.", "Registration", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshListOfClubMembers();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            using (FrmUpdateMember updateForm = new FrmUpdateMember(clubRegistrationQuery))
            {
                if (updateForm.ShowDialog() == DialogResult.OK)
                {
                    RefreshListOfClubMembers();
                }
            }
        }

        private bool ValidateInputs()
        {
            long studentId;
            int age;
            if (!long.TryParse(txtStudentID.Text.Trim(), out studentId))
            {
                MessageBox.Show("Enter a valid Student ID.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStudentID.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtLastName.Text) || string.IsNullOrWhiteSpace(txtFirstName.Text) || string.IsNullOrWhiteSpace(txtMiddleName.Text))
            {
                MessageBox.Show("Complete the name fields.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!int.TryParse(txtAge.Text.Trim(), out age) || age <= 0)
            {
                MessageBox.Show("Enter a valid age.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAge.Focus();
                return false;
            }
            if (cboGender.SelectedIndex < 0 || cboProgram.SelectedIndex < 0)
            {
                MessageBox.Show("Select a Gender and Program.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void ClearInputs()
        {
            txtStudentID.Clear();
            txtLastName.Clear();
            txtFirstName.Clear();
            txtMiddleName.Clear();
            txtAge.Clear();
            cboGender.SelectedIndex = -1;
            cboProgram.SelectedIndex = -1;
            txtStudentID.Focus();
        }
    }
}
