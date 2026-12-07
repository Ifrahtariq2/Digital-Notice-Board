namespace DigitalNoticeBoard
{
    partial class frmClassroomDisplay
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
            this.lblDateTime = new System.Windows.Forms.Label();
            this.lblClassroomTitle = new System.Windows.Forms.Label();
            this.pnlDisplay = new System.Windows.Forms.Panel();
            this.lblAnnouncementDateTime = new System.Windows.Forms.Label();
            this.lblAnnouncemnetMessage = new System.Windows.Forms.Label();
            this.lblAnnouncementTitle = new System.Windows.Forms.Label();
            this.lblDisplayStatus = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlDisplay.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.RoyalBlue;
            this.pnlHeader.Controls.Add(this.lblDateTime);
            this.pnlHeader.Controls.Add(this.lblClassroomTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(978, 80);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblDateTime
            // 
            this.lblDateTime.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDateTime.BackColor = System.Drawing.Color.Transparent;
            this.lblDateTime.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDateTime.ForeColor = System.Drawing.Color.White;
            this.lblDateTime.Location = new System.Drawing.Point(700, 25);
            this.lblDateTime.Name = "lblDateTime";
            this.lblDateTime.Size = new System.Drawing.Size(250, 30);
            this.lblDateTime.TabIndex = 1;
            this.lblDateTime.Text = "Date && Time";
            this.lblDateTime.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblDateTime.Click += new System.EventHandler(this.lblDateTime_Click);
            // 
            // lblClassroomTitle
            // 
            this.lblClassroomTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblClassroomTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClassroomTitle.ForeColor = System.Drawing.Color.White;
            this.lblClassroomTitle.Location = new System.Drawing.Point(27, 15);
            this.lblClassroomTitle.Name = "lblClassroomTitle";
            this.lblClassroomTitle.Size = new System.Drawing.Size(600, 40);
            this.lblClassroomTitle.TabIndex = 0;
            this.lblClassroomTitle.Text = "DIGITAL NOTICE BOARD";
            this.lblClassroomTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlDisplay
            // 
            this.pnlDisplay.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlDisplay.BackColor = System.Drawing.Color.White;
            this.pnlDisplay.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDisplay.Controls.Add(this.lblAnnouncementDateTime);
            this.pnlDisplay.Controls.Add(this.lblAnnouncemnetMessage);
            this.pnlDisplay.Controls.Add(this.lblAnnouncementTitle);
            this.pnlDisplay.Location = new System.Drawing.Point(80, 130);
            this.pnlDisplay.Name = "pnlDisplay";
            this.pnlDisplay.Size = new System.Drawing.Size(800, 400);
            this.pnlDisplay.TabIndex = 1;
            // 
            // lblAnnouncementDateTime
            // 
            this.lblAnnouncementDateTime.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblAnnouncementDateTime.BackColor = System.Drawing.Color.Transparent;
            this.lblAnnouncementDateTime.ForeColor = System.Drawing.Color.Gray;
            this.lblAnnouncementDateTime.Location = new System.Drawing.Point(30, 350);
            this.lblAnnouncementDateTime.Name = "lblAnnouncementDateTime";
            this.lblAnnouncementDateTime.Size = new System.Drawing.Size(740, 30);
            this.lblAnnouncementDateTime.TabIndex = 2;
            this.lblAnnouncementDateTime.Text = "Posted on: Date && Time";
            this.lblAnnouncementDateTime.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblAnnouncemnetMessage
            // 
            this.lblAnnouncemnetMessage.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblAnnouncemnetMessage.BackColor = System.Drawing.Color.Transparent;
            this.lblAnnouncemnetMessage.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAnnouncemnetMessage.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.lblAnnouncemnetMessage.Location = new System.Drawing.Point(30, 110);
            this.lblAnnouncemnetMessage.Name = "lblAnnouncemnetMessage";
            this.lblAnnouncemnetMessage.Size = new System.Drawing.Size(740, 220);
            this.lblAnnouncemnetMessage.TabIndex = 1;
            this.lblAnnouncemnetMessage.Text = "Announcement message will appear here...";
            this.lblAnnouncemnetMessage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblAnnouncementTitle
            // 
            this.lblAnnouncementTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblAnnouncementTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblAnnouncementTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAnnouncementTitle.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblAnnouncementTitle.Location = new System.Drawing.Point(30, 30);
            this.lblAnnouncementTitle.Name = "lblAnnouncementTitle";
            this.lblAnnouncementTitle.Size = new System.Drawing.Size(740, 50);
            this.lblAnnouncementTitle.TabIndex = 0;
            this.lblAnnouncementTitle.Text = "Announcement Title";
            this.lblAnnouncementTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDisplayStatus
            // 
            this.lblDisplayStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDisplayStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblDisplayStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDisplayStatus.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblDisplayStatus.Location = new System.Drawing.Point(80, 560);
            this.lblDisplayStatus.Name = "lblDisplayStatus";
            this.lblDisplayStatus.Size = new System.Drawing.Size(800, 30);
            this.lblDisplayStatus.TabIndex = 3;
            this.lblDisplayStatus.Text = "\t● DISPLAY ACTIVE";
            this.lblDisplayStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // frmClassroomDisplay
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 28F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(978, 594);
            this.Controls.Add(this.lblDisplayStatus);
            this.Controls.Add(this.pnlDisplay);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmClassroomDisplay";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Digital Notice Board - Classroom Display";
            this.pnlHeader.ResumeLayout(false);
            this.pnlDisplay.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblClassroomTitle;
        private System.Windows.Forms.Label lblDateTime;
        private System.Windows.Forms.Panel pnlDisplay;
        private System.Windows.Forms.Label lblAnnouncementTitle;
        private System.Windows.Forms.Label lblAnnouncementDateTime;
        private System.Windows.Forms.Label lblAnnouncemnetMessage;
        private System.Windows.Forms.Label lblDisplayStatus;
    }
}