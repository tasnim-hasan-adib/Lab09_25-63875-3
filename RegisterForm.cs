using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using ShopEase.Data;
using ShopEase.Utils;

namespace ShopEase.Forms
{
    public partial class RegisterForm : Form
    {
        private readonly UserRepository userRepository = new UserRepository();

        public string RegisteredUsername { get; private set; }

        public RegisterForm()
        {
            InitializeComponent();
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {
            cmbRole.SelectedIndex = 0; // Customer by default
            cmbLocation.SelectedIndex = 0;
        }

        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool isOwner = cmbRole.Text == "ShopOwner";
            grpShopDetails.Enabled = isOwner;
        }

        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
                e.Handled = true;
        }

        private bool ValidateInputs()
        {
            errorProvider.Clear();
            bool ok = true;

            if (!Validator.IsValidFullName(txtFullName.Text))
            {
                errorProvider.SetError(txtFullName, "Full name: 3-50 letters, spaces or dots.");
                ok = false;
            }
            if (!Validator.IsValidUsername(txtUsername.Text))
            {
                errorProvider.SetError(txtUsername, "Username: 4-20 letters, digits or underscore.");
                ok = false;
            }
            if (!Validator.IsValidEmail(txtEmail.Text))
            {
                errorProvider.SetError(txtEmail, "Enter a valid email, e.g. name@gmail.com");
                ok = false;
            }
            if (!Validator.IsValidPhone(txtPhone.Text))
            {
                errorProvider.SetError(txtPhone, "Enter 11 digits starting with 01.");
                ok = false;
            }
            if (txtPassword.Text.Length < 4)
            {
                errorProvider.SetError(txtPassword, "Password must be at least 4 characters.");
                ok = false;
            }
            if (txtConfirmPassword.Text != txtPassword.Text)
            {
                errorProvider.SetError(txtConfirmPassword, "Passwords do not match.");
                ok = false;
            }
            if (cmbRole.SelectedIndex < 0)
            {
                errorProvider.SetError(cmbRole, "Choose a role.");
                ok = false;
            }
            if (cmbRole.Text == "ShopOwner")
            {
                if (Validator.IsEmpty(txtShopName.Text))
                {
                    errorProvider.SetError(txtShopName, "Enter your shop name.");
                    ok = false;
                }
                if (cmbLocation.SelectedIndex < 0)
                {
                    errorProvider.SetError(cmbLocation, "Choose a shop location.");
                    ok = false;
                }
            }

            return ok;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            try
            {
                string username = txtUsername.Text.Trim();
                if (userRepository.UsernameExists(username))
                {
                    errorProvider.SetError(txtUsername, "This username is already taken.");
                    return;
                }
                if (userRepository.EmailExists(txtEmail.Text.Trim()))
                {
                    errorProvider.SetError(txtEmail, "This email is already registered.");
                    return;
                }

                bool isOwner = cmbRole.Text == "ShopOwner";
                userRepository.Register(
                    txtFullName.Text.Trim(),
                    username,
                    txtPassword.Text,
                    txtEmail.Text.Trim(),
                    txtPhone.Text.Trim(),
                    cmbRole.Text,
                    isOwner ? txtShopName.Text.Trim() : null,
                    isOwner ? cmbLocation.Text : null);

                string message = isOwner
                    ? "Account created. The Super Admin must approve your shop before you can log in."
                    : "Account created. You can log in now.";

                MessageBox.Show(message, "Registration successful",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                RegisteredUsername = username;
                this.DialogResult = DialogResult.OK;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
