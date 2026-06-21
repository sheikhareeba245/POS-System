using POS_System.Database;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace POS_System.Forms
{
    public partial class frmCategories : Form
    {
        private int selectedCategoryID = 0;

        public frmCategories()
        {
            InitializeComponent();
        }

        private void frmCategories_Load(object sender, EventArgs e)
        {
            LoadCategories();
        }

        private void LoadCategories()
        {
            DataTable dt = DatabaseHelper.FetchData(
                "SELECT CategoryID, CategoryName, Description FROM Categories WHERE IsActive = 1");
            dgvCategories.DataSource = dt;
            if (dgvCategories.Columns["CategoryID"] != null)
                dgvCategories.Columns["CategoryID"].Visible = false;
        }

        private void dgvCategories_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCategories.Rows[e.RowIndex];
                selectedCategoryID = Convert.ToInt32(row.Cells["CategoryID"].Value);
                txtCategoryName.Text = row.Cells["CategoryName"].Value.ToString();
                txtDescription.Text = row.Cells["Description"].Value?.ToString();
            }
        }

        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            { MessageBox.Show("Category name required!", "Validation"); return; }

            try
            {
                string query = @"INSERT INTO Categories (CategoryName, Description)
                                 VALUES (@Name, @Desc)";
                SqlParameter[] param = {
                    new SqlParameter("@Name", txtCategoryName.Text.Trim()),
                    new SqlParameter("@Desc", txtDescription.Text.Trim())
                };
                DatabaseHelper.ExecuteQuery(query, param);
                MessageBox.Show("Category added!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadCategories();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click_1(object sender, EventArgs e)
        {
            if (selectedCategoryID == 0)
            { MessageBox.Show("First Add Categories", "Warning"); return; }

            try
            {
                string query = @"UPDATE Categories SET 
                                 CategoryName = @Name, Description = @Desc
                                 WHERE CategoryID = @ID";
                SqlParameter[] param = {
                    new SqlParameter("@Name", txtCategoryName.Text.Trim()),
                    new SqlParameter("@Desc", txtDescription.Text.Trim()),
                    new SqlParameter("@ID",   selectedCategoryID)
                };
                DatabaseHelper.ExecuteQuery(query, param);
                MessageBox.Show("Category updated!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadCategories();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            if (selectedCategoryID == 0)
            { MessageBox.Show("First Add Categories!", "Warning"); return; }

            if (MessageBox.Show("Do you want to Delete?", "Confirm",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    string query = "UPDATE Categories SET IsActive = 0 WHERE CategoryID = @ID";
                    SqlParameter[] param = { new SqlParameter("@ID", selectedCategoryID) };
                    DatabaseHelper.ExecuteQuery(query, param);
                    MessageBox.Show("Category deleted!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                    LoadCategories();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnClear_Click_1(object sender, EventArgs e) { ClearFields(); }

        private void ClearFields()
        {
            selectedCategoryID = 0;
            txtCategoryName.Text = "";
            txtDescription.Text = "";
        }

        private void frmCategories_Load_1(object sender, EventArgs e)
        {
            LoadCategories();
        }
    }
}