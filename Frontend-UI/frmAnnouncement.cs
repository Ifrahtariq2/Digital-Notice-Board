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
    public partial class frmAnnouncement : Form
    {
        public frmAnnouncement()
        {
            InitializeComponent();
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void btnPublish_Click(object sender, EventArgs e)
        {
            string title = txtTitle.Text.Trim();
            string message = txtMessage.Text.Trim();

            if (title == "" || message == "")
            {
                MessageBox.Show("Please enter Announcement Title and Message.");
            }
            else
            {
                MessageBox.Show("Announcement Published Successfully!");

                txtTitle.Clear();
                txtMessage.Clear();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtTitle.Clear();
            txtMessage.Clear();
            txtTitle.Focus();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            frmAdminDashboard dashboard = new frmAdminDashboard();
            dashboard.Show();
            this.Hide();
        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblAnnouncemnetTitle_Click(object sender, EventArgs e)
        {

        }
    }
}
