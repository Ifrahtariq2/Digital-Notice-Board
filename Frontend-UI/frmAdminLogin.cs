using DigitalNoticeBoard.Database;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DigitalNoticeBoard
{
    public partial class frmAdminLogin : Form
    {
        public frmAdminLogin()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter Username and Password.");
                return;
            }

            try
            {
                AdminRepository repository = new AdminRepository();
                AdminAccount admin = repository.Login(username, password);

                if (admin == null)
                {
                    MessageBox.Show("Invalid Username or Password.");
                    return;
                }

                MessageBox.Show("Login Successful!");

                frmAdminDashboard dashboard = new frmAdminDashboard(admin);
                dashboard.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Database Error: " + ex.Message,
                    "Login Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void frmAdminLogin_Load(object sender, EventArgs e)
        {

        }
    }
}
