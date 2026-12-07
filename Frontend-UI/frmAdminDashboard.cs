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
    public partial class frmAdminDashboard : Form
    {
        public frmAdminDashboard()
        {
            InitializeComponent();
        }

        private void btnCreateAnnouncement_Click(object sender, EventArgs e)
        {
            frmAnnouncement announcement = new frmAnnouncement();
            announcement.Show();
            this.Hide();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            frmAdminLogin login = new frmAdminLogin();
            login.Show();
            this.Close();
        }

        private void btnClassroomDisplay_Click(object sender, EventArgs e)
        {
            frmClassroomDisplay display = new frmClassroomDisplay();
            display.Show();
            this.Hide();
        }

        private void btnViewAnnouncements_Click(object sender, EventArgs e)
        {
            frmViewAnnouncements view = new frmViewAnnouncements();
            view.Show();
            this.Hide();
        }

        private void pnlMain_Resize(object sender, EventArgs e)
        {
            int centerX = (pnlMain.ClientSize.Width - 718) / 2;
            int centerY = (pnlMain.ClientSize.Height - 170) / 2;

            btnCreateAnnouncement.Location = new Point(centerX, centerY);
            btnViewAnnouncements.Location = new Point(centerX + 418, centerY);

            btnClassroomDisplay.Location = new Point(centerX, centerY + 110);
            btnLogout.Location = new Point(centerX + 418, centerY + 110);
        }
    }
}
