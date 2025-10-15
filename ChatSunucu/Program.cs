using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

class Server
{
    private static Dictionary<TcpClient, string> clients = new Dictionary<TcpClient, string>();
    private static TcpListener server;

    static async Task Main(string[] args)
    {
        try
        {
            server = new TcpListener(IPAddress.Any, 8888);
            server.Start();
            Console.WriteLine("Sunucu başlatıldı. Bağlantılar bekleniyor...");

            while (true)
            {
                TcpClient client = await server.AcceptTcpClientAsync();

                Task.Run(() => HandleClient(client));
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Sunucu hatası: {ex.Message}");
        }
    }

    static async Task HandleClient(TcpClient client)
    {
        string username = null;
        try
        {
            NetworkStream stream = client.GetStream();
            byte[] buffer = new byte[1024];

            int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
            username = Encoding.UTF8.GetString(buffer, 0, bytesRead).Trim();

            lock (clients)
            {
                clients.Add(client, username);
            }

            Console.WriteLine($"{username} sohbete katıldı!");

            await BroadcastMessage($"{username} sohbete katıldı!", client);

            while ((bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length)) != 0)
            {
                string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                Console.WriteLine($"Alınan mesaj [{username}]: {message}");

                string formattedMessage = $"{username}: {message}";
                await BroadcastMessage(formattedMessage, client);
            }
        }
        catch (Exception)
        {

        }
        finally
        {
            if (username != null)
            {
                lock (clients)
                {
                    clients.Remove(client);
                }
                Console.WriteLine($"{username} sohbetten ayrıldı.");
                await BroadcastMessage($"{username} sohbetten ayrıldı.", null);
            }
            client.Close();
        }
    }

    static async Task BroadcastMessage(string message, TcpClient sender)
    {
        byte[] buffer = Encoding.UTF8.GetBytes(message);

        foreach (var clientEntry in clients)
        {
            if (clientEntry.Key != sender)
            {
                try
                {
                    NetworkStream stream = clientEntry.Key.GetStream();
                    await stream.WriteAsync(buffer, 0, buffer.Length);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Bir istemciye mesaj gönderilirken hata oluştu: {ex.Message}");
                }
            }
        }
    }
}
