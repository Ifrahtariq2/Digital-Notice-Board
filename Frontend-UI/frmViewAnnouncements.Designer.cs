namespace DigitalNoticeBoard
{
    partial class frmViewAnnouncements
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
            this.lblViewAnnouncementsTitle = new System.Windows.Forms.Label();
            this.lblAnnouncementsList = new System.Windows.Forms.Label();
            this.dvgAnnouncements = new System.Windows.Forms.DataGridView();
            this.btnBack = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dvgAnnouncements)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.RoyalBlue;
            this.pnlHeader.Controls.Add(this.lblViewAnnouncementsTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(978, 80);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblViewAnnouncementsTitle
            // 
            this.lblViewAnnouncementsTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblViewAnnouncementsTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblViewAnnouncementsTitle.ForeColor = System.Drawing.Color.White;
            this.lblViewAnnouncementsTitle.Location = new System.Drawing.Point(27, 15);
            this.lblViewAnnouncementsTitle.Name = "lblViewAnnouncementsTitle";
            this.lblViewAnnouncementsTitle.Size = new System.Drawing.Size(600, 40);
            this.lblViewAnnouncementsTitle.TabIndex = 0;
            this.lblViewAnnouncementsTitle.Text = "VIEW ANNOUNCEMENTS";
            this.lblViewAnnouncementsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblAnnouncementsList
            // 
            this.lblAnnouncementsList.BackColor = System.Drawing.Color.Transparent;
            this.lblAnnouncementsList.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAnnouncementsList.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblAnnouncementsList.Location = new System.Drawing.Point(50, 105);
            this.lblAnnouncementsList.Name = "lblAnnouncementsList";
            this.lblAnnouncementsList.Size = new System.Drawing.Size(500, 35);
            this.lblAnnouncementsList.TabIndex = 1;
            this.lblAnnouncementsList.Text = "ALL PUBLISHED ANNOUNCEMENTS";
            this.lblAnnouncementsList.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dvgAnnouncements
            // 
            this.dvgAnnouncements.AllowUserToAddRows = false;
            this.dvgAnnouncements.AllowUserToDeleteRows = false;
            this.dvgAnnouncements.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dvgAnnouncements.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dvgAnnouncements.BackgroundColor = System.Drawing.Color.White;
            this.dvgAnnouncements.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dvgAnnouncements.Location = new System.Drawing.Point(39, 155);
            this.dvgAnnouncements.Name = "dvgAnnouncements";
            this.dvgAnnouncements.RowHeadersWidth = 62;
            this.dvgAnnouncements.RowTemplate.Height = 28;
            this.dvgAnnouncements.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dvgAnnouncements.Size = new System.Drawing.Size(900, 370);
            this.dvgAnnouncements.TabIndex = 2;
            // 
            // btnBack
            // 
            this.btnBack.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnBack.BackColor = System.Drawing.Color.Firebrick;
            this.btnBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.Location = new System.Drawing.Point(39, 540);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(240, 45);
            this.btnBack.TabIndex = 3;
            this.btnBack.Text = "BACK TO DASHBOARD";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // frmViewAnnouncements
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 28F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(978, 594);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.dvgAnnouncements);
            this.Controls.Add(this.lblAnnouncementsList);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "frmViewAnnouncements";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Digital Notice Board - View Announcements";
            this.pnlHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dvgAnnouncements)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblViewAnnouncementsTitle;
        private System.Windows.Forms.Label lblAnnouncementsList;
        private System.Windows.Forms.DataGridView dvgAnnouncements;
        private System.Windows.Forms.Button btnBack;
    }
}