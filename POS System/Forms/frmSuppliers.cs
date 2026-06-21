using POS_System.Database;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace POS_System.Forms
{
    public partial class frmSuppliers : Form
    {
        private int selectedSupplierID = 0;

        public frmSuppliers()
        {
            InitializeComponent();
        }

        private void frmSuppliers_Load(object sender, EventArgs e)
        {
            LoadSuppliers();
        }

        private void LoadSuppliers()
        {
            DataTable dt = DatabaseHelper.FetchData(
                @"SELECT SupplierID, SupplierName, Phone, Email, Address 
                  FROM Suppliers WHERE IsActive = 1");
            dgvSuppliers.DataSource = dt;
            if (dgvSuppliers.Columns["SupplierID"] != null)
                dgvSuppliers.Columns["SupplierID"].Visible = false;
        }

        private void dgvSuppliers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvSuppliers.Rows[e.RowIndex];
                selectedSupplierID = Convert.ToInt32(row.Cells["SupplierID"].Value);
                txtSupplierName.Text = row.Cells["SupplierName"].Value.ToString();
                txtPhone.Text = row.Cells["Phone"].Value?.ToString();
                txtEmail.Text = row.Cells["Email"].Value?.ToString();
                txtAddress.Text = row.Cells["Address"].Value?.ToString();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSupplierName.Text))
            { MessageBox.Show("Supplier name required!", "Validation"); return; }

            try
            {
                string query = @"INSERT INTO Suppliers (SupplierName, Phone, Email, Address)
                                 VALUES (@Name, @Phone, @Email, @Address)";
                SqlParameter[] param = {
                    new SqlParameter("@Name",    txtSupplierName.Text.Trim()),
                    new SqlParameter("@Phone",   txtPhone.Text.Trim()),
                    new SqlParameter("@Email",   txtEmail.Text.Trim()),
                    new SqlParameter("@Address", txtAddress.Text.Trim())
                };
                DatabaseHelper.ExecuteQuery(query, param);
                MessageBox.Show("Supplier added!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadSuppliers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedSupplierID == 0)
            { MessageBox.Show("Pehle supplier select karo!", "Warning"); return; }

            try
            {
                string query = @"UPDATE Suppliers SET
                    SupplierName = @Name, Phone = @Phone,
                    Email = @Email, Address = @Address
                    WHERE SupplierID = @ID";
                SqlParameter[] param = {
                    new SqlParameter("@Name",    txtSupplierName.Text.Trim()),
                    new SqlParameter("@Phone",   txtPhone.Text.Trim()),
                    new SqlParameter("@Email",   txtEmail.Text.Trim()),
                    new SqlParameter("@Address", txtAddress.Text.Trim()),
                    new SqlParameter("@ID",      selectedSupplierID)
                };
                DatabaseHelper.ExecuteQuery(query, param);
                MessageBox.Show("Supplier updated!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadSuppliers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedSupplierID == 0)
            { MessageBox.Show("Pehle supplier select karo!", "Warning"); return; }

            if (MessageBox.Show("Delete karna chahte ho?", "Confirm",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    string query = "UPDATE Suppliers SET IsActive = 0 WHERE SupplierID = @ID";
                    SqlParameter[] param = { new SqlParameter("@ID", selectedSupplierID) };
                    DatabaseHelper.ExecuteQuery(query, param);
                    MessageBox.Show("Supplier deleted!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                    LoadSuppliers();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e) { ClearFields(); }

        private void ClearFields()
        {
            selectedSupplierID = 0;
            txtSupplierName.Text = "";
            txtPhone.Text = "";
            txtEmail.Text = "";
            txtAddress.Text = "";
        }
    }
}
