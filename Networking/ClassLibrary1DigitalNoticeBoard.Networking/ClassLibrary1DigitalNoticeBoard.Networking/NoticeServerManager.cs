
using System;
using System.Data;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using DigitalNoticeBoard.Database;

namespace DigitalNoticeBoard.Networking
{
    public static class NoticeServerManager
    {
        private static readonly NoticeServer server =
            new NoticeServer();

        private const int Port = 5000;

        static NoticeServerManager()
        {
            server.ClientConnected += SendLatestAnnouncementAsync;
        }

        public static bool IsRunning
        {
            get { return server.IsRunning; }
        }

        public static int ConnectedClients
        {
            get { return server.ConnectedClientCount; }
        }

        public static void StartServer()
        {
            if (!server.IsRunning)
                server.StartServer(Port);
        }

        private static async Task SendLatestAnnouncementAsync(
            TcpClient client)
        {
            try
            {
                AnnouncementRepository repository =
                    new AnnouncementRepository();

                DataTable announcements =
                    repository.GetAllAnnouncements();

                foreach (DataRow row in announcements.Rows)
                {
                    if (row["ExpiryDate"] != DBNull.Value &&
                        Convert.ToDateTime(row["ExpiryDate"]) <= DateTime.Now)
                    {
                        continue;
                    }

                    string title = Convert.ToString(row["Title"]);
                    string message = Convert.ToString(row["Message"]);

                    string encodedTitle = Convert.ToBase64String(
                        Encoding.UTF8.GetBytes(title));

                    string encodedMessage = Convert.ToBase64String(
                        Encoding.UTF8.GetBytes(message));

                    string postedAt = row["PostedAt"] == DBNull.Value
                        ? DateTime.Now.ToString("o")
                        : Convert.ToDateTime(row["PostedAt"]).ToString("o");

                    string packet =
                        "ANN|" +
                        Convert.ToInt32(row["AnnouncementID"]) + "|" +
                        encodedTitle + "|" +
                        encodedMessage + "|" +
                        postedAt;

                    await server.SendToClientAsync(client, packet);
                    return;
                }
            }
            catch
            {
                // A history delivery failure must not crash the server.
            }
        }

        public static async Task BroadcastAsync(string message)
        {
            if (!server.IsRunning)
                StartServer();

            await server.BroadcastMessageAsync(message);
        }

        public static void StopServer()
        {
            if (server.IsRunning)
                server.StopServer();
        }
    }
}
