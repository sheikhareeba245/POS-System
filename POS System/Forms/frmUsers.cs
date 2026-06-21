//using POS_System.Database;
//using System;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.Data;
//using System.Data.SqlClient;
//using System.Drawing;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Windows.Forms;

//namespace POS_System.Forms
//{
//    public partial class frmUsers : Form
//    {
//        private string currentRunningRole;

//        public frmUsers(string role)
//        {
//            InitializeComponent();
//            currentRunningRole = role; 
//        }
//    }
//}
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using POS_System.Database;

namespace POS_System.Forms
{
    public partial class frmUsers : Form
    {
        private int selectedUserID = 0;
        private string userRole;

        public frmUsers(string role)
        {
            InitializeComponent();
            userRole = role;
        }

        private void frmUsers_Load(object sender, EventArgs e)
        {
            // Only Access Admin
            if (userRole != "Admin")
            {
                MessageBox.Show("Access Denied!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            // Role combobox
            cmbRole.Items.Add("Admin");
            cmbRole.Items.Add("Cashier");
            cmbRole.SelectedIndex = 1;

            LoadUsers();
        }

        private void LoadUsers()
        {
            DataTable dt = DatabaseHelper.FetchData(
                "SELECT UserID, FullName, Username, Role, IsActive FROM Users");
            dgvUsers.DataSource = dt;
            if (dgvUsers.Columns["UserID"] != null)
                dgvUsers.Columns["UserID"].Visible = false;
        }

        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvUsers.Rows[e.RowIndex];
                selectedUserID = Convert.ToInt32(row.Cells["UserID"].Value);
                txtFullName.Text = row.Cells["FullName"].Value.ToString();
                txtUsername.Text = row.Cells["Username"].Value.ToString();
                txtPassword.Text = "";
                cmbRole.Text = row.Cells["Role"].Value.ToString();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

        }

        private void btnClear_Click(object sender, EventArgs e) { ClearFields(); }

        private void ClearFields()
        {
            selectedUserID = 0;
            txtFullName.Text = "";
            txtUsername.Text = "";
            txtPassword.Text = "";
            cmbRole.SelectedIndex = 1;
        }
    }
}