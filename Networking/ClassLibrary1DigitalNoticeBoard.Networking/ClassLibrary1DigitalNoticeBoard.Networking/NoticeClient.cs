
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
        private StreamReader reader;
        private StreamWriter writer;

        private CancellationTokenSource cancellationTokenSource;

        private readonly SemaphoreSlim sendLock =
            new SemaphoreSlim(1, 1);

        public bool IsConnected
        {
            get { return client != null && client.Connected; }
        }

        public event Action<string> MessageReceived;

        public async Task ConnectAsync(string serverIP, int port)
        {
            try
            {
                client = new TcpClient();

                await client.ConnectAsync(serverIP, port);

                stream = client.GetStream();

                reader = new StreamReader(
                    stream, Encoding.UTF8, false, 1024, true);

                writer = new StreamWriter(
                    stream, new UTF8Encoding(false), 1024, true);

                writer.AutoFlush = true;

                cancellationTokenSource =
                    new CancellationTokenSource();

                _ = ReceiveMessagesAsync(
                    cancellationTokenSource.Token);
            }
            catch (Exception ex)
            {
                Disconnect();

                throw new Exception(
                    "Could not connect to server: " + ex.Message);
            }
        }

        private async Task ReceiveMessagesAsync(
            CancellationToken token)
        {
            try
            {
                while (!token.IsCancellationRequested)
                {
                    string message = await reader.ReadLineAsync();

                    if (message == null)
                        break;

                    MessageReceived?.Invoke(message);
                }
            }
            catch (Exception)
            {
                // Connection closed or interrupted.
            }
            finally
            {
                Disconnect();
            }
        }

        public async Task SendMessageAsync(string message)
        {
            if (!IsConnected)
                throw new InvalidOperationException(
                    "Client is not connected.");

            await sendLock.WaitAsync();

            try
            {
                await writer.WriteLineAsync(message);
            }
            finally
            {
                sendLock.Release();
            }
        }

        public void Disconnect()
        {
            if (cancellationTokenSource != null)
            {
                cancellationTokenSource.Cancel();
                cancellationTokenSource.Dispose();
                cancellationTokenSource = null;
            }

            if (reader != null)
            {
                reader.Dispose();
                reader = null;
            }

            if (writer != null)
            {
                writer.Dispose();
                writer = null;
            }

            if (stream != null)
            {
                stream.Dispose();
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
