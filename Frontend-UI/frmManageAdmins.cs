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
    public partial class frmManageAdmins : Form
    {
        public frmManageAdmins()
        {
            InitializeComponent();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            frmAdminDashboard dashboard = new frmAdminDashboard();
            dashboard.Show();
            this.Hide();
        }

        private void btnAddAdmin_Click(object sender, EventArgs e)
        {
            frmAddAdmin addAdmin = new frmAddAdmin();
            addAdmin.Show();
            this.Hide();
        }

        private void btnUpdateAdmin_Click(object sender, EventArgs e)
        {

        }
    }
}
