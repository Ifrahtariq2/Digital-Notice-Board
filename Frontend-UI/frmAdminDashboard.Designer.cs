namespace DigitalNoticeBoard
{
    partial class frmAdminDashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblDashboardTitle = new System.Windows.Forms.Label();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnClassroomDisplay = new System.Windows.Forms.Button();
            this.btnViewAnnouncements = new System.Windows.Forms.Button();
            this.btnCreateAnnouncement = new System.Windows.Forms.Button();
            this.btnManageAdmins = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.RoyalBlue;
            this.pnlHeader.Controls.Add(this.lblWelcome);
            this.pnlHeader.Controls.Add(this.lblDashboardTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(978, 80);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblWelcome
            // 
            this.lblWelcome.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblWelcome.BackColor = System.Drawing.Color.Transparent;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcome.ForeColor = System.Drawing.Color.White;
            this.lblWelcome.Location = new System.Drawing.Point(700, 25);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(250, 30);
            this.lblWelcome.TabIndex = 1;
            this.lblWelcome.Text = "Welcome, Admin!";
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblDashboardTitle
            // 
            this.lblDashboardTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblDashboardTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDashboardTitle.ForeColor = System.Drawing.Color.White;
            this.lblDashboardTitle.Location = new System.Drawing.Point(27, 15);
            this.lblDashboardTitle.Name = "lblDashboardTitle";
            this.lblDashboardTitle.Size = new System.Drawing.Size(500, 40);
            this.lblDashboardTitle.TabIndex = 0;
            this.lblDashboardTitle.Text = "DIGITAL NOTICE BOARD";
            this.lblDashboardTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.btnManageAdmins);
            this.pnlMain.Controls.Add(this.btnLogout);
            this.pnlMain.Controls.Add(this.btnClassroomDisplay);
            this.pnlMain.Controls.Add(this.btnViewAnnouncements);
            this.pnlMain.Controls.Add(this.btnCreateAnnouncement);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 80);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(978, 514);
            this.pnlMain.TabIndex = 1;
            this.pnlMain.Resize += new System.EventHandler(this.pnlMain_Resize);
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.Firebrick;
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(339, 360);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(300, 60);
            this.btnLogout.TabIndex = 3;
            this.btnLogout.Text = "LOGOUT";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnClassroomDisplay
            // 
            this.btnClassroomDisplay.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnClassroomDisplay.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClassroomDisplay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClassroomDisplay.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClassroomDisplay.ForeColor = System.Drawing.Color.White;
            this.btnClassroomDisplay.Location = new System.Drawing.Point(130, 250);
            this.btnClassroomDisplay.Name = "btnClassroomDisplay";
            this.btnClassroomDisplay.Size = new System.Drawing.Size(300, 60);
            this.btnClassroomDisplay.TabIndex = 2;
            this.btnClassroomDisplay.Text = "CLASSROOM DISPLAY";
            this.btnClassroomDisplay.UseVisualStyleBackColor = false;
            this.btnClassroomDisplay.Click += new System.EventHandler(this.btnClassroomDisplay_Click);
            // 
            // btnViewAnnouncements
            // 
            this.btnViewAnnouncements.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnViewAnnouncements.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewAnnouncements.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewAnnouncements.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewAnnouncements.ForeColor = System.Drawing.Color.White;
            this.btnViewAnnouncements.Location = new System.Drawing.Point(548, 140);
            this.btnViewAnnouncements.Name = "btnViewAnnouncements";
            this.btnViewAnnouncements.Size = new System.Drawing.Size(300, 60);
            this.btnViewAnnouncements.TabIndex = 1;
            this.btnViewAnnouncements.Text = "VIEW ANNOUNCEMENTS";
            this.btnViewAnnouncements.UseVisualStyleBackColor = false;
            this.btnViewAnnouncements.Click += new System.EventHandler(this.btnViewAnnouncements_Click);
            // 
            // btnCreateAnnouncement
            // 
            this.btnCreateAnnouncement.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnCreateAnnouncement.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCreateAnnouncement.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateAnnouncement.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCreateAnnouncement.ForeColor = System.Drawing.Color.White;
            this.btnCreateAnnouncement.Location = new System.Drawing.Point(130, 140);
            this.btnCreateAnnouncement.Name = "btnCreateAnnouncement";
            this.btnCreateAnnouncement.Size = new System.Drawing.Size(300, 60);
            this.btnCreateAnnouncement.TabIndex = 0;
            this.btnCreateAnnouncement.Text = "CREATE ANNOUNCEMENT";
            this.btnCreateAnnouncement.UseVisualStyleBackColor = false;
            this.btnCreateAnnouncement.Click += new System.EventHandler(this.btnCreateAnnouncement_Click);
            // 
            // btnManageAdmins
            // 
            this.btnManageAdmins.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnManageAdmins.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnManageAdmins.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnManageAdmins.ForeColor = System.Drawing.Color.White;
            this.btnManageAdmins.Location = new System.Drawing.Point(548, 250);
            this.btnManageAdmins.Name = "btnManageAdmins";
            this.btnManageAdmins.Size = new System.Drawing.Size(300, 60);
            this.btnManageAdmins.TabIndex = 4;
            this.btnManageAdmins.Text = "MANAGE ADMINS";
            this.btnManageAdmins.UseVisualStyleBackColor = false;
            this.btnManageAdmins.Click += new System.EventHandler(this.btnManageAdmins_Click);
            // 
            // frmAdminDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 28F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(978, 594);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmAdminDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Digital Notice Board - Admin Dashboard";
            this.pnlHeader.ResumeLayout(false);
            this.pnlMain.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblDashboardTitle;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Button btnCreateAnnouncement;
        private System.Windows.Forms.Button btnClassroomDisplay;
        private System.Windows.Forms.Button btnViewAnnouncements;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnManageAdmins;
    }
}