using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace InjectionDemo
{
    public partial class InjectionForm : Form
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["ShopEaseDB"].ConnectionString;

        public InjectionForm()
        {
            InitializeComponent();
        }

        private static string Hash(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        private void btnUnsafe_Click(object sender, EventArgs e)
        {
            string sql = "SELECT FullName, Role FROM Users WHERE Username = '" + txtUsername.Text +
                         "' AND PasswordHash = '" + Hash(txtPassword.Text) + "'";
            txtSql.Text = sql;

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    con.Open();
                    ShowResult(cmd, isUnsafe: true);
                }
            }
            catch (SqlException ex)
            {
                lblResult.ForeColor = Color.Firebrick;
                lblResult.Text = "SQL Error: " + ex.Message;
            }
        }

        private void btnSafe_Click(object sender, EventArgs e)
        {
            string sql = "SELECT FullName, Role FROM Users WHERE Username = @username AND PasswordHash = @hash";
            string hash = Hash(txtPassword.Text);
            txtSql.Text = sql + "\r\n\r\n@username = " + txtUsername.Text + "\r\n@hash = " + hash;

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@username", txtUsername.Text);
                    cmd.Parameters.AddWithValue("@hash", hash);
                    con.Open();
                    ShowResult(cmd, isUnsafe: false);
                }
            }
            catch (SqlException ex)
            {
                lblResult.ForeColor = Color.Firebrick;
                lblResult.Text = "SQL Error: " + ex.Message;
            }
        }

        private void ShowResult(SqlCommand cmd, bool isUnsafe)
        {
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                if (reader.Read())
                {
                    lblResult.ForeColor = isUnsafe ? Color.DarkRed : Color.SeaGreen;
                    lblResult.Text = "Logged in as " + reader["FullName"] + " (" + reader["Role"] + ")";
                }
                else
                {
                    lblResult.ForeColor = Color.SeaGreen;
                    lblResult.Text = "Login refused: wrong username or password.";
                }
            }
        }
    }
}
