
using System;
using System.Drawing;
using System.Windows.Forms;
using DigitalNoticeBoard.Networking;
using DigitalNoticeBoard.Database;

namespace NetworkingTest
{
    public partial class Form1 : Form
    {
        private NoticeServer server;
        private NoticeClient client;
        private DatabaseConnection db;

        private Button btnStartServer;
        private Button btnConnect;
        private Button btnBroadcast;
        private Button btnDisconnect;
        private Button btnTestDatabase;

        private TextBox txtMessage;
        private Label lblStatus;
        private Label lblReceived;

        public Form1()
        {
            InitializeComponent();

            db = new DatabaseConnection();

            CreateTestInterface();
        }

        private void CreateTestInterface()
        {
            this.Text = "Digital Notice Board - TCP and Database Test";
            this.Size = new Size(550, 430);

            btnStartServer = new Button();
            btnStartServer.Text = "Start Server";
            btnStartServer.Location = new Point(30, 30);
            btnStartServer.Size = new Size(130, 40);
            btnStartServer.Click += BtnStartServer_Click;
            this.Controls.Add(btnStartServer);

            btnConnect = new Button();
            btnConnect.Text = "Connect Client";
            btnConnect.Location = new Point(180, 30);
            btnConnect.Size = new Size(130, 40);
            btnConnect.Click += BtnConnect_Click;
            this.Controls.Add(btnConnect);

            txtMessage = new TextBox();
            txtMessage.Location = new Point(30, 100);
            txtMessage.Size = new Size(300, 30);
            this.Controls.Add(txtMessage);

            btnBroadcast = new Button();
            btnBroadcast.Text = "Broadcast";
            btnBroadcast.Location = new Point(350, 95);
            btnBroadcast.Size = new Size(120, 35);
            btnBroadcast.Click += BtnBroadcast_Click;
            this.Controls.Add(btnBroadcast);

            btnDisconnect = new Button();
            btnDisconnect.Text = "Disconnect";
            btnDisconnect.Location = new Point(30, 155);
            btnDisconnect.Size = new Size(130, 35);
            btnDisconnect.Click += BtnDisconnect_Click;
            this.Controls.Add(btnDisconnect);

            lblStatus = new Label();
            lblStatus.Location = new Point(30, 210);
            lblStatus.Size = new Size(450, 30);
            lblStatus.Text = "Status: Not connected";
            this.Controls.Add(lblStatus);

            lblReceived = new Label();
            lblReceived.Location = new Point(30, 250);
            lblReceived.Size = new Size(450, 40);
            lblReceived.Text = "Received announcement: None";
            this.Controls.Add(lblReceived);

            btnTestDatabase = new Button();
            btnTestDatabase.Text = "Test Database Connection";
            btnTestDatabase.Location = new Point(30, 310);
            btnTestDatabase.Size = new Size(220, 40);
            btnTestDatabase.Click += BtnTestDatabase_Click;
            this.Controls.Add(btnTestDatabase);
        }

        private void BtnStartServer_Click(object sender, EventArgs e)
        {
            try
            {
                server = new NoticeServer();
                server.StartServer(5000);

                lblStatus.Text = "Server started on port 5000.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void BtnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                client = new NoticeClient();

                client.MessageReceived += message =>
                {
                    if (!IsDisposed)
                    {
                        BeginInvoke(new Action(() =>
                        {
                            lblReceived.Text =
                                "Received announcement: " + message;
                        }));
                    }
                };

                await client.ConnectAsync("127.0.0.1", 5000);

                lblStatus.Text = "Client connected to server!";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void BtnBroadcast_Click(object sender, EventArgs e)
        {
            try
            {
                if (server == null)
                {
                    MessageBox.Show("Start the server first.");
                    return;
                }

                await server.BroadcastMessageAsync(txtMessage.Text);

                lblStatus.Text = "Announcement broadcast successfully.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void BtnDisconnect_Click(object sender, EventArgs e)
        {
            if (client != null)
            {
                client.Disconnect();
                client = null;
            }

            if (server != null)
            {
                server.StopServer();
                server = null;
            }

            lblStatus.Text = "Disconnected.";
        }

        // Test database connection and retrieve admin records
        private void BtnTestDatabase_Click(object sender, EventArgs e)
        {
            try
            {
                AdminRepository repository = new AdminRepository();

                var admins = repository.GetAllAdmins(1);

                MessageBox.Show(
                    "Database retrieval successful!\n\n" +
                    "Admin records found: " + admins.Rows.Count,
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Database retrieval failed!\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (client != null)
                client.Disconnect();

            if (server != null)
                server.StopServer();

            base.OnFormClosing(e);
        }
    }
}
