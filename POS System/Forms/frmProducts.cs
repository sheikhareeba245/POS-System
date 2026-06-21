using POS_System.Database;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace POS_System.Forms
{
    public partial class frmProducts : Form
    {
        // Selected products for ID Store
        private int selectedProductID = 0;

        public frmProducts()
        {
            InitializeComponent();
        }

        // Form load
        private void frmProducts_Load(object sender, EventArgs e)
        {
            LoadCategories();
            LoadSuppliers();
            LoadProducts();
        }

        //  Load Categories in ComboBox
        private void LoadCategories()
        {
            DataTable dt = DatabaseHelper.FetchData(
                "SELECT CategoryID, CategoryName FROM Categories WHERE IsActive = 1");
            cmbCategory.DisplayMember = "CategoryName";
            cmbCategory.ValueMember = "CategoryID";
            cmbCategory.DataSource = dt;
            cmbCategory.SelectedIndex = -1;
        }

        // Add suppliers in ComboBox
        private void LoadSuppliers()
        {
            DataTable dt = DatabaseHelper.FetchData(
                "SELECT SupplierID, SupplierName FROM Suppliers WHERE IsActive = 1");
            cmbSupplier.DisplayMember = "SupplierName";
            cmbSupplier.ValueMember = "SupplierID";
            cmbSupplier.DataSource = dt;
            cmbSupplier.SelectedIndex = -1;
        }

        // Load Products in DataGrid View
          private void LoadProducts(string search = "")
        {
            string query = @"SELECT 
        p.ProductID,
        p.PoductName AS [Product Name],
        c.CategoryName AS [Category],
        s.SupplierName AS [Supplier],
        p.Price,
        p.StockQTY AS [Stock],
        p.MinStockyQTY AS [Min Stock],
        CASE WHEN p.StockQTY <= p.MinStockyQTY 
             THEN 'Low Stock' ELSE 'OK' END AS [Status]
    FROM Products p
    LEFT JOIN Categories c ON p.CATEGORYID = c.CategoryID
    LEFT JOIN Suppliers s  ON p.SupplierID = s.SupplierID
    WHERE p.IsActive = 1
    AND p.PoductName LIKE @Search";

            SqlParameter[] param = {
        new SqlParameter("@Search", "%" + search + "%")
    };

            DataTable dt = DatabaseHelper.FetchData(query, param);
            dgvProducts.DataSource = dt;

            if (dgvProducts.Columns["ProductID"] != null)
                dgvProducts.Columns["ProductID"].Visible = false;
        }

        // Search
        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadProducts(txtSearch.Text.Trim());
        }

        
        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvProducts.Rows[e.RowIndex];
                selectedProductID = Convert.ToInt32(row.Cells["ProductID"].Value);
                txtProductName.Text = row.Cells["Product Name"].Value.ToString();
                txtPrice.Text = row.Cells["Price"].Value.ToString();
                txtStock.Text = row.Cells["Stock"].Value.ToString();
                txtMinStock.Text = row.Cells["Min Stock"].Value.ToString();

                // Set ComboBox 
                foreach (DataRowView item in cmbCategory.Items)
                    if (item["CategoryName"].ToString() == row.Cells["Category"].Value.ToString())
                    { cmbCategory.SelectedItem = item; break; }

                foreach (DataRowView item in cmbSupplier.Items)
                    if (item["SupplierName"].ToString() == row.Cells["Supplier"].Value.ToString())
                    { cmbSupplier.SelectedItem = item; break; }
            }
        }

        // Validation
        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            { MessageBox.Show("Poduct name required!", "Validation"); return false; }

            if (cmbCategory.SelectedIndex == -1)
            { MessageBox.Show("Select Category!", "Validation"); return false; }

            if (cmbSupplier.SelectedIndex == -1)
            { MessageBox.Show("Select Supplier!", "Validation"); return false; }

            decimal price;
            if (!decimal.TryParse(txtPrice.Text, out price) || price <= 0)
            { MessageBox.Show("Enter Valid Price!", "Validation"); return false; }

            int stock;
            if (!int.TryParse(txtStock.Text, out stock) || stock < 0)
            { MessageBox.Show("Enter Valid Stock Quantity!", "Validation"); return false; }

            // FIX: Added missing validation block for Minimum Stock parameter
            int minStock;
            if (string.IsNullOrWhiteSpace(txtMinStock.Text) || !int.TryParse(txtMinStock.Text, out minStock) || minStock < 0)
            { MessageBox.Show("Enter Valid minimum stock Quantity !", "Validation"); return false; }

            return true;
        }

        // ADD Product
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            try
            {
                string query = @"INSERT INTO Products 
                    (PoductName, CATEGORYID, SupplierID, Price, StockQTY, MinStockyQTY)
                    VALUES (@Name, @CatID, @SupID, @Price, @Stock, @MinStock)";

                SqlParameter[] param = {
                    new SqlParameter("@Name",     txtProductName.Text.Trim()),
                    new SqlParameter("@CatID",    cmbCategory.SelectedValue),
                    new SqlParameter("@SupID",    cmbSupplier.SelectedValue),
                    new SqlParameter("@Price",    decimal.Parse(txtPrice.Text)),
                    new SqlParameter("@Stock",    int.Parse(txtStock.Text)),
                    new SqlParameter("@MinStock", int.Parse(txtMinStock.Text))
                };

                DatabaseHelper.ExecuteQuery(query, param);
                MessageBox.Show("Product added successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearFields();
                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // UPDATE Product
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedProductID == 0)
            { MessageBox.Show("First Select any Product!", "Warning"); return; }

            if (!ValidateInputs()) return;

            try
            {
                string query = @"UPDATE Products SET
                    PoductName   = @Name,
                    CATEGORYID    = @CatID,
                    SupplierID    = @SupID,
                    Price         = @Price,
                    StockQTY      = @Stock,
                    MinStockyQTY   = @MinStock
                    WHERE ProductID = @ID";

                SqlParameter[] param = {
                    new SqlParameter("@Name",     txtProductName.Text.Trim()),
                    new SqlParameter("@CatID",    cmbCategory.SelectedValue),
                    new SqlParameter("@SupID",    cmbSupplier.SelectedValue),
                    new SqlParameter("@Price",    decimal.Parse(txtPrice.Text)),
                    new SqlParameter("@Stock",    int.Parse(txtStock.Text)),
                    new SqlParameter("@MinStock", int.Parse(txtMinStock.Text)),
                    new SqlParameter("@ID",       selectedProductID)
                };

                DatabaseHelper.ExecuteQuery(query, param);
                MessageBox.Show("Product updated!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearFields();
                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedProductID == 0)
            { MessageBox.Show("First Select any Product!", "Warning"); return; }

            if (MessageBox.Show("Do you want to delete?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    string query = "UPDATE Products SET IsActive = 0 WHERE ProductID = @ID";
                    SqlParameter[] param = {
                        new SqlParameter("@ID", selectedProductID)
                    };

                    DatabaseHelper.ExecuteQuery(query, param);
                    MessageBox.Show("Product deleted!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ClearFields();
                    LoadProducts();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Clear fields
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
        private void ClearFields()
        {
            selectedProductID = 0;
            txtProductName.Text = "";
            txtPrice.Text = "";
            txtStock.Text = "";
            txtMinStock.Text = "";
            cmbCategory.SelectedIndex = -1;
            cmbSupplier.SelectedIndex = -1;
        }
    }
}