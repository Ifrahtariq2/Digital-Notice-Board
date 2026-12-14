
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DigitalNoticeBoard.Networking
{
    public class NoticeServer
    {
        private TcpListener listener;

        private readonly ConcurrentDictionary<TcpClient, SemaphoreSlim>
            connectedClients =
            new ConcurrentDictionary<TcpClient, SemaphoreSlim>();

        private CancellationTokenSource cancellationTokenSource;

        public event Func<TcpClient, Task> ClientConnected;

        public bool IsRunning { get; private set; }

        public int ConnectedClientCount
        {
            get { return connectedClients.Count; }
        }

        public void StartServer(int port)
        {
            if (IsRunning)
                return;

            listener = new TcpListener(IPAddress.Any, port);
            listener.Start();

            cancellationTokenSource =
                new CancellationTokenSource();

            IsRunning = true;

            Task.Run(() =>
                AcceptClientsAsync(cancellationTokenSource.Token));
        }

        private async Task AcceptClientsAsync(
            CancellationToken token)
        {
            try
            {
                while (!token.IsCancellationRequested)
                {
                    TcpClient client =
                        await listener.AcceptTcpClientAsync();

                    SemaphoreSlim clientLock =
                        new SemaphoreSlim(1, 1);

                    connectedClients.TryAdd(client, clientLock);

                    _ = HandleClientAsync(client, token);

                    Func<TcpClient, Task> handler = ClientConnected;

                    if (handler != null)
                    {
                        try
                        {
                            await handler(client);
                        }
                        catch (Exception)
                        {
                            RemoveClient(client);
                        }
                    }
                }
            }
            catch (ObjectDisposedException) { }
            catch (SocketException) { }
        }

        private async Task HandleClientAsync(
            TcpClient client,
            CancellationToken token)
        {
            try
            {
                NetworkStream stream = client.GetStream();
                byte[] buffer = new byte[1024];

                while (!token.IsCancellationRequested)
                {
                    int bytesRead = await stream.ReadAsync(
                        buffer, 0, buffer.Length, token);

                    if (bytesRead == 0)
                        break;
                }
            }
            catch (Exception) { }
            finally
            {
                RemoveClient(client);
            }
        }

        public async Task SendToClientAsync(
            TcpClient client,
            string message)
        {
            if (!connectedClients.TryGetValue(
                client, out SemaphoreSlim clientLock))
            {
                return;
            }

            byte[] data =
                Encoding.UTF8.GetBytes(message + "\n");

            await clientLock.WaitAsync();

            try
            {
                if (client.Connected)
                {
                    NetworkStream stream = client.GetStream();

                    await stream.WriteAsync(
                        data, 0, data.Length);

                    await stream.FlushAsync();
                }
            }
            catch (Exception)
            {
                RemoveClient(client);
            }
            finally
            {
                clientLock.Release();
            }
        }

        public async Task BroadcastMessageAsync(string message)
        {
            if (!IsRunning)
                throw new InvalidOperationException(
                    "Server is not running.");

            if (string.IsNullOrWhiteSpace(message))
                throw new ArgumentException(
                    "Message cannot be empty.");

            List<Task> tasks = new List<Task>();

            foreach (var entry in connectedClients)
            {
                tasks.Add(
                    SendToClientAsync(entry.Key, message));
            }

            await Task.WhenAll(tasks);
        }

        private void RemoveClient(TcpClient client)
        {
            if (connectedClients.TryRemove(
                client, out SemaphoreSlim clientLock))
            {
                client.Close();
            }
        }

        public void StopServer()
        {
            if (!IsRunning)
                return;

            IsRunning = false;

            cancellationTokenSource.Cancel();

            listener.Stop();

            foreach (TcpClient client in connectedClients.Keys)
            {
                RemoveClient(client);
            }

            cancellationTokenSource.Dispose();
            cancellationTokenSource = null;
        }
    }
}
