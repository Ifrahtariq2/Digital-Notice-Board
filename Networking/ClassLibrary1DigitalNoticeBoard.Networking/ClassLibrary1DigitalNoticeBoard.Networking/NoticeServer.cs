
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.IO;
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

        public bool IsRunning { get; private set; }

        public int ConnectedClientCount
        {
            get { return connectedClients.Count; }
        }

        // Start the TCP Server
        public void StartServer(int port)
        {
            if (IsRunning)
                throw new InvalidOperationException(
                    "Server is already running.");

            listener = new TcpListener(IPAddress.Any, port);

            listener.Start();

            cancellationTokenSource =
                new CancellationTokenSource();

            IsRunning = true;

            Task.Run(() =>
                AcceptClientsAsync(cancellationTokenSource.Token));
        }

        // Accept multiple classroom clients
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
                }
            }
            catch (ObjectDisposedException)
            {
                // Listener was stopped.
            }
            catch (SocketException)
            {
                if (!token.IsCancellationRequested)
                    StopServer();
            }
        }

        // Monitor connected clients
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
            catch (IOException) { }
            catch (SocketException) { }
            catch (OperationCanceledException) { }

            finally
            {
                RemoveClient(client);
            }
        }

        // Broadcast announcement to all connected clients
        public async Task BroadcastMessageAsync(string message)
        {
            if (!IsRunning)
                throw new InvalidOperationException(
                    "Server is not running.");

            if (string.IsNullOrWhiteSpace(message))
                throw new ArgumentException(
                    "Message cannot be empty.");

            byte[] data = Encoding.UTF8.GetBytes(message + "\n");

            List<Task> broadcastTasks = new List<Task>();

            foreach (var entry in connectedClients)
            {
                broadcastTasks.Add(
                    SendToClientAsync(entry.Key, entry.Value, data));
            }

            await Task.WhenAll(broadcastTasks);
        }

        // Send message to an individual client
        private async Task SendToClientAsync(
            TcpClient client,
            SemaphoreSlim clientLock,
            byte[] data)
        {
            await clientLock.WaitAsync();

            try
            {
                if (!client.Connected)
                {
                    RemoveClient(client);
                    return;
                }

                NetworkStream stream = client.GetStream();

                await stream.WriteAsync(data, 0, data.Length);

                await stream.FlushAsync();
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

        // Remove disconnected clients
        private void RemoveClient(TcpClient client)
        {
            if (connectedClients.TryRemove(
                client, out SemaphoreSlim clientLock))
            {
                client.Close();
                clientLock.Dispose();
            }
        }

        // Stop the TCP Server
        public void StopServer()
        {
            if (!IsRunning)
                return;

            IsRunning = false;

            cancellationTokenSource.Cancel();

            listener.Stop();

            foreach (var client in connectedClients.Keys)
            {
                RemoveClient(client);
            }

            cancellationTokenSource.Dispose();
        }
    }
}

