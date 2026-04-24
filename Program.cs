using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

class testserver
{
    static async Task Main()
    {
        // Railway injects the PORT environment variable automatically
        string portEnv = Environment.GetEnvironmentVariable("PORT") ?? "5000";
        int port = int.Parse(portEnv);

        var listener = new TcpListener(IPAddress.Any, port);
        listener.Start();
        Console.WriteLine("[Server] Listening on port " + port);

        while (true)
        {
            TcpClient client = await listener.AcceptTcpClientAsync();
            Console.WriteLine("[Server] Client connected: " + client.Client.RemoteEndPoint);
            _ = HandleClientAsync(client);
        }
    }

    static async Task HandleClientAsync(TcpClient client)
    {
        using (client)
        {
            NetworkStream stream = client.GetStream();
            byte[] buffer = new byte[4096];

            while (true)
            {
                int bytesRead;
                try
                {
                    bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                    if (bytesRead == 0) break;
                }
                catch
                {
                    break;
                }

                string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                Console.WriteLine("[Server] Received: " + message);

                string response = "Echo: " + message;
                byte[] responseBytes = Encoding.UTF8.GetBytes(response);
                await stream.WriteAsync(responseBytes, 0, responseBytes.Length);
                Console.WriteLine("[Server] Sent: " + response);
            }

            Console.WriteLine("[Server] Client disconnected.");
        }
    }
}