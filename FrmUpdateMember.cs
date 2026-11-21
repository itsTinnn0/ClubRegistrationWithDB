using System;
using System.Data;
using System.Windows.Forms;

namespace ClubRegistrationWithDB
{
    public partial class FrmUpdateMember : Form
    {
        private ClubRegistrationQuery clubRegistrationQuery;

        public FrmUpdateMember(ClubRegistrationQuery query)
        {
            clubRegistrationQuery = query;
            InitializeComponent();
        }

        private void FrmUpdateMember_Load(object sender, EventArgs e)
        {
            DataTable members = clubRegistrationQuery.GetMembers();
            cboStudentID.DataSource = members;
            cboStudentID.DisplayMember = "StudentId";
            cboStudentID.ValueMember = "StudentId";
            if (members.Rows.Count > 0) LoadSelectedMember();
        }

        private void cboStudentID_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboStudentID.SelectedValue != null && cboStudentID.SelectedValue is long) LoadSelectedMember();
            else if (cboStudentID.SelectedItem is DataRowView) LoadSelectedMember();
        }

        private void LoadSelectedMember()
        {
            long studentId;
            if (cboStudentID.SelectedItem is DataRowView rowView)
                studentId = Convert.ToInt64(rowView["StudentId"]);
            else if (!long.TryParse(Convert.ToString(cboStudentID.SelectedValue), out studentId))
                return;

            DataRow row = clubRegistrationQuery.GetMember(studentId);
            if (row == null) return;
            txtLastName.Text = Convert.ToString(row["LastName"]);
            txtFirstName.Text = Convert.ToString(row["FirstName"]);
            txtMiddleName.Text = Convert.ToString(row["MiddleName"]);
            txtAge.Text = Convert.ToString(row["Age"]);
            cboGender.Text = Convert.ToString(row["Gender"]);
            cboProgram.Text = Convert.ToString(row["Program"]);
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            long studentId;
            int age;
            if (!long.TryParse(Convert.ToString(cboStudentID.SelectedValue), out studentId))
            {
                MessageBox.Show("Select a Student ID.", "Update", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtLastName.Text) || string.IsNullOrWhiteSpace(txtFirstName.Text) || string.IsNullOrWhiteSpace(txtMiddleName.Text))
            {
                MessageBox.Show("Complete the name fields.", "Update", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(txtAge.Text.Trim(), out age) || age <= 0)
            {
                MessageBox.Show("Enter a valid age.", "Update", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboGender.SelectedIndex < 0 || cboProgram.SelectedIndex < 0)
            {
                MessageBox.Show("Select a Gender and Program.", "Update", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool updated = clubRegistrationQuery.UpdateStudent(studentId, txtFirstName.Text.Trim(), txtMiddleName.Text.Trim(), txtLastName.Text.Trim(), age, cboGender.Text, cboProgram.Text);
            if (updated)
            {
                MessageBox.Show("Member updated successfully.", "Update", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
        }
    }
}
