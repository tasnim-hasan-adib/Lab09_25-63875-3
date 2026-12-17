using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using ShopEase.Data;
using ShopEase.Models;
using ShopEase.Utils;

namespace ShopEase.Forms
{
    public partial class LoginForm : Form
    {
        private readonly UserRepository userRepository = new UserRepository();
        private int failedAttempts = 0;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";

            if (Validator.IsEmpty(txtUsername.Text) || Validator.IsEmpty(txtPassword.Text))
            {
                lblMessage.Text = "Please enter both username and password.";
                return;
            }

            try
            {
                string error;
                User user = userRepository.Login(txtUsername.Text.Trim(), txtPassword.Text, out error);

                if (user == null)
                {
                    failedAttempts++;
                    lblMessage.Text = error + " (attempt " + failedAttempts + " of 3)";
                    txtPassword.Clear();
                    txtPassword.Focus();

                    if (failedAttempts >= 3)
                    {
                        btnLogin.Enabled = false;
                        lblMessage.Text = "Too many failed attempts. Please restart the application.";
                    }
                    return;
                }

                failedAttempts = 0;
                Session.CurrentUser = user;

                Form dashboard = user.CreateDashboard(); 
                dashboard.FormClosed += Dashboard_FormClosed;
                dashboard.Show();
                this.Hide();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Cannot reach the database.\n\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Dashboard_FormClosed(object sender, FormClosedEventArgs e)
        {
            Session.Logout();
            txtUsername.Clear();
            txtPassword.Clear();
            lblMessage.Text = "";
            this.Show();
            txtUsername.Focus();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void lnkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (RegisterForm reg = new RegisterForm())
            {
                if (reg.ShowDialog(this) == DialogResult.OK)
                {
                    txtUsername.Text = reg.RegisteredUsername;
                    txtPassword.Clear();
                    txtPassword.Focus();
                    lblMessage.Text = "";
                }
            }
        }

        private void lnkTestConnection_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string message;
            if (DbHelper.TestConnection(out message))
                MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show(message, "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
