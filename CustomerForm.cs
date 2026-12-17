using System;
using System.Windows.Forms;
using ShopEase.Models;

namespace ShopEase.Forms
{
    public partial class CustomerForm : Form
    {
        private readonly Customer customer;

        public CustomerForm(Customer customer)
        {
            InitializeComponent();
            this.customer = customer;
        }

        private void CustomerForm_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = "Welcome, " + customer.FullName;
            lblInfo.Text = "Logged in as Customer (" + customer.Username + ")";
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show("Do you want to log out?", "Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer == DialogResult.Yes)
                this.Close();
        }
    }
}
