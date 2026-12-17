using System;
using System.Windows.Forms;
using ShopEase.Models;

namespace ShopEase.Forms
{
    public partial class ShopOwnerForm : Form
    {
        private readonly ShopOwner owner;

        public ShopOwnerForm(ShopOwner owner)
        {
            InitializeComponent();
            this.owner = owner;
        }

        private void ShopOwnerForm_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = owner.ShopName + " - Shop Owner Dashboard";
            lblInfo.Text = "Logged in as " + owner.FullName + " (" + owner.Username + ")";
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
