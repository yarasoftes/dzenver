using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;

class Server
{
    const int port = 8888;
    const string logFile = "server_log.txt";

    static void Main()
    {
        TcpListener listener = new TcpListener(IPAddress.Any, port);
        listener.Start();
        Console.WriteLine($"Сервер запущен на порту {port}. Ожидание клиента...");

        while (true)
        {
            using (TcpClient client = listener.AcceptTcpClient())
            using (NetworkStream stream = client.GetStream())
            {
                byte[] buffer = new byte[4096];
                int bytesRead = stream.Read(buffer, 0, buffer.Length);
                string received = Encoding.UTF8.GetString(buffer, 0, bytesRead).Trim();

                // Формат запроса: "сдвиг|текст"
                string[] parts = received.Split('|', 2);
                if (parts.Length != 2 || !int.TryParse(parts[0], out int shift))
                {
                    string error = "Ошибка: неверный формат. Ожидается: сдвиг|текст";
                    byte[] errBytes = Encoding.UTF8.GetBytes(error);
                    stream.Write(errBytes, 0, errBytes.Length);
                    continue;
                }

                string text = parts[1];
                string encrypted = CaesarEncrypt(text, shift);

                // Логирование
                string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Сдвиг: {shift}; Текст: {text}; Зашифровано: {encrypted}";
                Console.WriteLine(logEntry);
                File.AppendAllText(logFile, logEntry + Environment.NewLine);

                byte[] response = Encoding.UTF8.GetBytes(encrypted);
                stream.Write(response, 0, response.Length);
            }
        }
    }

    static string CaesarEncrypt(string text, int shift)
    {
        // Нормализуем сдвиг для алфавита из 26 букв
        shift = ((shift % 26) + 26) % 26;
        StringBuilder result = new StringBuilder();
        foreach (char c in text)
        {
            if (char.IsUpper(c))
                result.Append((char)((c - 'A' + shift) % 26 + 'A'));
            else if (char.IsLower(c))
                result.Append((char)((c - 'a' + shift) % 26 + 'a'));
            else
                result.Append(c);
        }
        return result.ToString();
    }
}