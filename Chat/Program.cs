using System;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

class Client
{
    private static TcpClient client;
    private static NetworkStream stream;

    private static Dictionary<string, ConsoleColor> userColors = new Dictionary<string, ConsoleColor>();

    private static List<ConsoleColor> availableColors = new List<ConsoleColor>
    {
        ConsoleColor.Cyan, ConsoleColor.Magenta, ConsoleColor.Green,
        ConsoleColor.Red, ConsoleColor.Yellow, ConsoleColor.Blue
    };

    private static int nextColorIndex = 0;


    static async Task Main(string[] args)
    {
        try
        {
            client = new TcpClient();
            await client.ConnectAsync("127.0.0.1", 8888);
            stream = client.GetStream();

            Console.Write("Lütfen kullanıcı adınızı girin: ");
            string username = Console.ReadLine();
            byte[] usernameBytes = Encoding.UTF8.GetBytes(username);
            await stream.WriteAsync(usernameBytes, 0, usernameBytes.Length);

            Console.WriteLine($"Hoşgeldiniz, {username} ");

            Task.Run(ReceiveMessages);


            while (true)
            {
                string message = Console.ReadLine();
                if (message.ToLower() == "exit")
                {
                    break;
                }

                byte[] buffer = Encoding.UTF8.GetBytes(message);
                await stream.WriteAsync(buffer, 0, buffer.Length);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Hata: {ex.Message}");
        }
        finally
        {
            client?.Close();
        }
    }

    static async Task ReceiveMessages()
    {
        byte[] buffer = new byte[1024];
        int bytesRead;

        try
        {
            while ((bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length)) > 0)
            {
                string receivedMessage = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                int colonIndex = receivedMessage.IndexOf(':');

                if (colonIndex > 0)
                {
                    string username = receivedMessage.Substring(0, colonIndex);
                    string message = receivedMessage.Substring(colonIndex);

                    ConsoleColor userColor = GetColorForUser(username);

                    Console.ForegroundColor = userColor;
                    Console.Write(username);
                    Console.ResetColor();
                    Console.WriteLine(message);
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine(receivedMessage);
                    Console.ResetColor();
                }
            }
        }
        catch (Exception)
        {
            Console.WriteLine("Sunucu bağlantısı kesildi.");
        }
    }

    static ConsoleColor GetColorForUser(string username)
    {
        if (userColors.ContainsKey(username))
        {
            return userColors[username];
        }

        ConsoleColor color = availableColors[nextColorIndex];

        nextColorIndex++;

        if (nextColorIndex >= availableColors.Count)
        {
            nextColorIndex = 0;
        }

        userColors.Add(username, color);

        return color;
    }
}