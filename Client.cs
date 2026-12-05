using System;
using System.Net.Sockets;
using System.Text;

class Client
{
    static void Main()
    {
        const string serverIp = "127.0.0.1";
        const int port = 8888;

        Console.Write("Введите текст для шифрования: ");
        string message = Console.ReadLine();

        Console.Write("Введите сдвиг (целое число): ");
        if (!int.TryParse(Console.ReadLine(), out int shift))
        {
            Console.WriteLine("Некорректный сдвиг.");
            return;
        }

        // Формат запроса: "сдвиг|текст"
        string request = $"{shift}|{message}";

        using (TcpClient client = new TcpClient(serverIp, port))
        using (NetworkStream stream = client.GetStream())
        {
            byte[] data = Encoding.UTF8.GetBytes(request);
            stream.Write(data, 0, data.Length);

            byte[] buffer = new byte[4096];
            int bytesRead = stream.Read(buffer, 0, buffer.Length);
            string response = Encoding.UTF8.GetString(buffer, 0, bytesRead);

            Console.WriteLine($"Зашифрованный текст от сервера: {response}");
        }

        Console.WriteLine("Нажмите любую клавишу для выхода...");
        Console.ReadKey();
    }
}