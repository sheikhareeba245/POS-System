using POS_System.Database;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace POS_System.Forms
{
    public partial class frmNewSale : Form
    {
        // DataTable for Cart
        private DataTable cartTable;
        private int loggedUserID = 1; 

        public frmNewSale()
        {
            InitializeComponent();
        }

        private void frmNewSale_Load(object sender, EventArgs e)
        {
            // Cart table setup
            cartTable = new DataTable();
            cartTable.Columns.Add("ProductID", typeof(int));
            cartTable.Columns.Add("Product", typeof(string));
            cartTable.Columns.Add("Price", typeof(decimal));
            cartTable.Columns.Add("Quantity", typeof(int));
            cartTable.Columns.Add("Total", typeof(decimal));

            dgvCart.DataSource = cartTable;

            // Hide The Product
            dgvCart.Columns["ProductID"].Visible = false;

            LoadProducts();
        }

        // Load Products in combobox
        private void LoadProducts()
        {
            DataTable dt = DatabaseHelper.FetchData(
                @"SELECT ProductID, PoductName, Price, StockQTY 
                  FROM Products WHERE IsActive = 1 AND StockQTY > 0");
            cmbProducts.DisplayMember = "PoductName";
            cmbProducts.ValueMember = "ProductID";
            cmbProducts.DataSource = dt;
            cmbProducts.SelectedIndex = -1;
        }

        // Add products in cart
        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (cmbProducts.SelectedIndex == -1)
            { MessageBox.Show("Please select the product!", "Warning"); return; }

            int qty;
            if (!int.TryParse(txtQuantity.Text, out qty) || qty <= 0)
            { MessageBox.Show("Enter valid quantity!", "Warning"); return; }

            //Selected Products in Cart
            DataRowView selected = (DataRowView)cmbProducts.SelectedItem;
            int productID = Convert.ToInt32(selected["ProductID"]);
            string name = selected["PoductName"].ToString();
            decimal price = Convert.ToDecimal(selected["Price"]);
            int stock = Convert.ToInt32(selected["StockQTY"]);

            // Stock check
            if (qty > stock)
            {
                MessageBox.Show($"Only {stock} available units !", "Stock Alert");
                return;
            }

            // Already in Cart
            foreach (DataRow row in cartTable.Rows)
            {
                if (Convert.ToInt32(row["ProductID"]) == productID)
                {
                    MessageBox.Show("Already in cart!", "Warning");
                    return;
                }
            }

            // Add in cart
            cartTable.Rows.Add(productID, name, price, qty, price * qty);
            CalculateTotal();

            txtQuantity.Text = "1";
            cmbProducts.SelectedIndex = -1;
        }

        // Calculate Total
        private void CalculateTotal()
        {
            decimal subtotal = 0;
            foreach (DataRow row in cartTable.Rows)
                subtotal += Convert.ToDecimal(row["Total"]);

            decimal discount = 0;
            decimal.TryParse(txtDiscount.Text, out discount);

            decimal tax = subtotal * 0.05m; // 5% tax
            decimal netTotal = subtotal - discount + tax;

            lblSubtotal.Text = "Subtotal: Rs. " + subtotal.ToString("N2");
            lblDiscount.Text = "Discount: Rs. " + discount.ToString("N2");
            lblTax.Text = "Tax (5%): Rs. " + tax.ToString("N2");
            lblTotal.Text = "Total:    Rs. " + netTotal.ToString("N2");
        }

        private void txtDiscount_TextChanged(object sender, EventArgs e)
        {
            CalculateTotal();
        }

        // Complete Sale
        private void btnCompleteSale_Click(object sender, EventArgs e)
        {
            if (cartTable.Rows.Count == 0)
            { MessageBox.Show("Cart is empty!", "Warning"); return; }

            decimal subtotal = 0;
            foreach (DataRow row in cartTable.Rows)
                subtotal += Convert.ToDecimal(row["Total"]);

            decimal discount = 0;
            decimal.TryParse(txtDiscount.Text, out discount);
            decimal tax = subtotal * 0.05m;
            decimal netTotal = subtotal - discount + tax;

            try
            {
                // Save Sale Record
                string saleQuery = @"INSERT INTO Sales 
                    (UserID, TotalAmount, Discount, Tax, NetAmount)
                    VALUES (@UserID, @Total, @Discount, @Tax, @Net);
                    SELECT SCOPE_IDENTITY();";

                SqlParameter[] saleParam = {
                    new SqlParameter("@UserID",   loggedUserID),
                    new SqlParameter("@Total",    subtotal),
                    new SqlParameter("@Discount", discount),
                    new SqlParameter("@Tax",      tax),
                    new SqlParameter("@Net",      netTotal)
                };

                DataTable dtSale = DatabaseHelper.FetchData(saleQuery, saleParam);
                int newSaleID = Convert.ToInt32(dtSale.Rows[0][0]);

                
                foreach (DataRow row in cartTable.Rows)
                {
                    int pid = Convert.ToInt32(row["ProductID"]);
                    int qty = Convert.ToInt32(row["Quantity"]);
                    decimal price = Convert.ToDecimal(row["Price"]);
                    decimal total = Convert.ToDecimal(row["Total"]);

                    // Insert SaleItem 
                    string itemQuery = @"INSERT INTO SaleItems 
                        (SaleID, ProductID, Quantity, UnitPrice, TotalPrice)
                        VALUES (@SaleID, @PID, @Qty, @Price, @Total)";

                    SqlParameter[] itemParam = {
                        new SqlParameter("@SaleID", newSaleID),
                        new SqlParameter("@PID",    pid),
                        new SqlParameter("@Qty",    qty),
                        new SqlParameter("@Price",  price),
                        new SqlParameter("@Total",  total)
                    };
                    DatabaseHelper.ExecuteQuery(itemQuery, itemParam);

                    // Minus Stock 
                    string stockQuery = @"UPDATE Products 
                        SET StockQTY = StockQTY - @Qty 
                        WHERE ProductID = @PID";
                    SqlParameter[] stockParam = {
                        new SqlParameter("@Qty", qty),
                        new SqlParameter("@PID", pid)
                    };
                    DatabaseHelper.ExecuteQuery(stockQuery, stockParam);
                }

                MessageBox.Show(
                    $"Sale Complete!\nTotal: Rs. {netTotal:N2}",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Cart clear 
                cartTable.Rows.Clear();
                txtDiscount.Text = "0";
                CalculateTotal();
                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Sale cancel
        private void btnCancelSale_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you want to cancel sale?", "Confirm",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                cartTable.Rows.Clear();
                txtDiscount.Text = "0";
                CalculateTotal();
            }
        }
    }
}