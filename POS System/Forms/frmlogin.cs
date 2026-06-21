using POS_System.Database;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace POS_System.Forms
{
    public partial class frmlogin : Form
    {
        public frmlogin()
        {
            InitializeComponent();
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            //Step 1: Input Validation
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                lblError.Text = "Please enter your username!";
                return;
            }
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                lblError.Text = "Please enter your password!";
                return;
            }
            //Check from Database
            try
            {
                string query = @"SELECT UserID,FullName,Role From Users
                             Where Username = @Username
                             AND Password = @Password 
                             AND IsActive = 1";
                SqlParameter[] parameters =
                    {
                    new SqlParameter("@Username", txtUsername.Text.Trim()),
                    new SqlParameter("@Password", txtPassword.Text.Trim())

                };
                DataTable dt = DatabaseHelper.FetchData(query, parameters);
                //Step 3: Check user exists
                if (dt.Rows.Count > 0)
                {
                    //Login Succesfull
                    string role = dt.Rows[0]["Role"].ToString();
                    string fullName = dt.Rows[0]["FullName"].ToString();
                    MessageBox.Show($"Welcome {fullName}!Login Successful","Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    //Open Dashboard
                    frmDashboard dashboard = new frmDashboard(role, fullName);
                    dashboard.Show();
                    this.Hide();
                }
                else
                {
                    //Wrong crendentials
                    lblError.Text = "Invalid Username and Password";
                    txtPassword.Clear();
                    txtUsername.Focus();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //Login through enter key
        private void txtPassword_KeyPress(Object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
                btnLogin_Click(sender, e);
        }
    }
}
