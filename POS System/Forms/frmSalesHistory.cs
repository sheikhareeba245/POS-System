using POS_System.Database;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace POS_System.Forms
{
    public partial class frmSalesHistory : Form
    {
        public frmSalesHistory()
        {
            InitializeComponent();
        }

        private void frmSalesHistory_Load(object sender, EventArgs e)
        {
            dtpFrom.Value = DateTime.Today;
            dtpTo.Value = DateTime.Today;
            LoadSales();
        }

        private void LoadSales()
        {
            try
            {
                string query = @"SELECT 
                    s.SaleID,
                    u.FullName AS [Cashier],
                    s.TotalAmount AS [Total],
                    s.Discount,
                    s.Tax,
                    s.NetAmount AS [Net Amount],
                    s.SaleDate AS [Date]
                FROM Sales s
                JOIN Users u ON s.UserID = u.UserID
                WHERE CAST(s.SaleDate AS DATE) 
                    BETWEEN @From AND @To
                ORDER BY s.SaleDate DESC";

                SqlParameter[] param = {
                    new SqlParameter("@From", dtpFrom.Value.Date),
                    new SqlParameter("@To",   dtpTo.Value.Date)
                };

                DataTable dt = DatabaseHelper.FetchData(query, param);
                dgvSales.DataSource = dt;

                if (dgvSales.Columns["SaleID"] != null)
                    dgvSales.Columns["SaleID"].Visible = false;

                decimal total = 0;
                foreach (DataRow row in dt.Rows)
                    total += Convert.ToDecimal(row["Net Amount"]);

                lblTotalSales.Text = "Total Sales: Rs. " + total.ToString("N2");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            LoadSales();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            dtpFrom.Value = DateTime.Today;
            dtpTo.Value = DateTime.Today;
            LoadSales();
        }
    }
}