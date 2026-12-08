
using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DigitalNoticeBoard.Networking
{
    public class NoticeClient
    {
        private TcpClient client;
        private NetworkStream stream;
        private CancellationTokenSource cancellationTokenSource;
        private readonly SemaphoreSlim sendLock = new SemaphoreSlim(1, 1);

        public bool IsConnected
        {
            get { return client != null && client.Connected; }
        }

        // Raised whenever an announcement is received
        public event Action<string> MessageReceived;

        // Connect to the TCP server
        public async Task ConnectAsync(string serverIP, int port)
        {
            try
            {
                client = new TcpClient();

                await client.ConnectAsync(serverIP, port);

                stream = client.GetStream();

                cancellationTokenSource = new CancellationTokenSource();

                _ = ReceiveMessagesAsync(cancellationTokenSource.Token);
            }
            catch (Exception ex)
            {
                Disconnect();
                throw new Exception("Could not connect to server: " + ex.Message);
            }
        }

        // Receive announcements from the server
        private async Task ReceiveMessagesAsync(CancellationToken token)
        {
            byte[] buffer = new byte[1024];

            try
            {
                while (!token.IsCancellationRequested)
                {
                    int bytesRead = await stream.ReadAsync(
                        buffer, 0, buffer.Length, token);

                    if (bytesRead == 0)
                        break;

                    string message = Encoding.UTF8.GetString(
                        buffer, 0, bytesRead);

                    MessageReceived?.Invoke(message);
                }
            }
            catch (Exception)
            {
                // Connection may have been closed
            }
            finally
            {
                Disconnect();
            }
        }

        // Send a message to the server
        public async Task SendMessageAsync(string message)
        {
            if (!IsConnected)
                throw new InvalidOperationException("Client is not connected.");

            byte[] data = Encoding.UTF8.GetBytes(message + "\n");

            await sendLock.WaitAsync();

            try
            {
                await stream.WriteAsync(data, 0, data.Length);
                await stream.FlushAsync();
            }
            finally
            {
                sendLock.Release();
            }
        }

        // Disconnect from the server
        public void Disconnect()
        {
            if (cancellationTokenSource != null)
            {
                cancellationTokenSource.Cancel();
                cancellationTokenSource.Dispose();
                cancellationTokenSource = null;
            }

            if (stream != null)
            {
                stream.Close();
                stream = null;
            }

            if (client != null)
            {
                client.Close();
                client = null;
            }
        }
    }
}
