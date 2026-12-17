using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using ShopEase.Data;
using ShopEase.Models;

namespace ShopEase.Forms
{
    public partial class SuperAdminForm : Form
    {
        private readonly SuperAdmin admin;
        private readonly UserRepository userRepository = new UserRepository();
        private bool loading = true;

        public SuperAdminForm(SuperAdmin admin)
        {
            InitializeComponent();
            this.admin = admin;
        }

        private void SuperAdminForm_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = "Welcome, " + admin.FullName;
            cmbRoleFilter.SelectedIndex = 0;
            cmbStatusFilter.SelectedIndex = 0;
            loading = false;
            LoadUsers();
        }

        private void LoadUsers()
        {
            if (loading) return;

            try
            {
                DataTable table = userRepository.GetAllUsers(
                    txtSearch.Text.Trim(),
                    cmbRoleFilter.Text,
                    cmbStatusFilter.Text);

                dgvUsers.DataSource = table;

                if (dgvUsers.Columns.Count > 0)
                {
                    dgvUsers.Columns["UserId"].HeaderText = "ID";
                    dgvUsers.Columns["FullName"].HeaderText = "Full name";
                    dgvUsers.Columns["ShopName"].HeaderText = "Shop";
                    dgvUsers.Columns["CreatedAt"].HeaderText = "Joined";
                    dgvUsers.Columns["CreatedAt"].DefaultCellStyle.Format = "dd-MMM-yyyy";
                    dgvUsers.Columns["UserId"].FillWeight = 35;
                    dgvUsers.Columns["Email"].FillWeight = 140;
                }

                int pending = table.Select("Status = 'Pending'").Length;
                lblSummary.Text = "Users: " + table.Rows.Count + "    Pending approvals: " + pending;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Filters_Changed(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void dgvUsers_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvUsers.Rows[e.RowIndex];
            string status = Convert.ToString(row.Cells["Status"].Value);
            if (status == "Pending")
                e.CellStyle.BackColor = Color.LightYellow;
            else if (status == "Suspended")
                e.CellStyle.BackColor = Color.MistyRose;
        }

        private int SelectedUserId()
        {
            if (dgvUsers.CurrentRow == null) return -1;
            return Convert.ToInt32(dgvUsers.CurrentRow.Cells["UserId"].Value);
        }

        private void ChangeStatus(string newStatus)
        {
            int id = SelectedUserId();
            if (id < 0)
            {
                MessageBox.Show("Select a user first.", "No selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string name = dgvUsers.CurrentRow.Cells["FullName"].Value.ToString();
            DialogResult answer = MessageBox.Show("Set " + name + " to '" + newStatus + "'?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes)
                return;

            try
            {
                if (userRepository.ChangeStatus(id, newStatus))
                    LoadUsers();
                else
                    MessageBox.Show("The Super Admin account cannot be changed.", "Not allowed",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnApprove_Click(object sender, EventArgs e)
        {
            ChangeStatus("Active");
        }

        private void btnSuspend_Click(object sender, EventArgs e)
        {
            ChangeStatus("Suspended");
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
