using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using POS_System.Database;
using POS_System.Forms;

namespace POS_System.Forms
{
    public partial class frmDashboard : Form
    {
        private string userRole;
        private string userName;

        // The ONLY constructor for this class
        public frmDashboard(string role, string fullName)
        {
            InitializeComponent();
            userRole = role;
            userName = fullName;
            this.Text = $"POS System - {fullName} ({role})";
        }

        private void frmDashboard_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = "Welcome, " + userName;

            if (userRole == "Cashier")
            {
                btnUsers.Visible = false;
            }

            LoadDashboardStats();
        }

        private void LoadDashboardStats()
        {
            try
            {
                DataTable dt1 = DatabaseHelper.FetchData("SELECT COUNT(*) AS Total FROM Products WHERE IsActive = 1");
                lblCard1Value.Text = dt1.Rows[0]["Total"].ToString();

                DataTable dt2 = DatabaseHelper.FetchData("SELECT COUNT(*) AS Total FROM Categories WHERE IsActive = 1");
                lblCard2Value.Text = dt2.Rows[0]["Total"].ToString();

                DataTable dt3 = DatabaseHelper.FetchData(
                   @"SELECT COUNT(*) AS Total FROM Sales 
                     WHERE CAST(SaleDate AS DATE) = CAST(GETDATE() AS DATE)");
                lblCard3Value.Text = dt3.Rows[0]["Total"].ToString();

                DataTable dt4 = DatabaseHelper.FetchData(
                    @"SELECT COUNT(*) AS Total FROM Products 
                      WHERE StockQTY <= MinStockyQTY AND IsActive = 1");
                lblCard4Value.Text = dt4.Rows[0]["Total"].ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Stats Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you want to logout?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                new frmlogin().Show();
                this.Close();
            }
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            new frmProducts().ShowDialog();
            LoadDashboardStats();
        }

        private void btnCategories_Click(object sender, EventArgs e)
        {
            new frmCategories().ShowDialog();
        }

        private void btnSuppliers_Click(object sender, EventArgs e)
        {
            new frmSuppliers().ShowDialog();
        }

        private void btnNewSale_Click(object sender, EventArgs e)
        {
            new frmNewSale().ShowDialog();
            LoadDashboardStats();
        }

        private void btnSalesHistory_Click(object sender, EventArgs e)
        {
            new frmSalesHistory().ShowDialog();
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            new frmUsers(userRole).ShowDialog();
        }

        private void lblCard1Title_Click(object sender, EventArgs e) { }

        private void lblCard3Value_Click(object sender, EventArgs e) { }
    }
}