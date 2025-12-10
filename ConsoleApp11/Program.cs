using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using static System.Console;

class Program
{
    static async Task Main()
    {
        IPAddress ipAddress = IPAddress.Any;
        int port = 12345;
        //задание 1 сервер
        /*var listener = new TcpListener(ipAddress, port);
        try
        {
            listener.Start();
            WriteLine($"Сервер запущен и ожидает соединение на порту {port}...");

            using (var client = await listener.AcceptTcpClientAsync())
            {
                var stream = client.GetStream();

                byte[] buffer = new byte[1024];
                int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                IPEndPoint remoteEndPoint = client.Client.RemoteEndPoint as IPEndPoint;
                string clientIp = remoteEndPoint?.Address.ToString();

                WriteLine($"В {DateTime.Now:HH:mm} от {clientIp} получена строка: {message}");

                string response = "Привет, клиент!";
                byte[] responseBytes = Encoding.UTF8.GetBytes(response);
                await stream.WriteAsync(responseBytes, 0, responseBytes.Length);
            }
        }
        catch (Exception ex)
        {
            WriteLine($"Ошибка: {ex.Message}");
        }
        finally
        {
            listener.Stop();
        }*/
        TcpListener listener = new TcpListener(IPAddress.Any, port);
        listener.Start();
        WriteLine($"Асинхронный сервер запущен на порту {port}. Ожидает подключений...");

        while (true)
        {
            TcpClient client = await listener.AcceptTcpClientAsync();
            _ = HandleClientAsync(client);
        }

    }
    static async Task HandleClientAsync(TcpClient client)
    {
        using (client)
        {
            NetworkStream stream = client.GetStream();

            byte[] buffer = new byte[1024];
            int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
            string request = Encoding.UTF8.GetString(buffer, 0, bytesRead);
            WriteLine($"Получен запрос: {request}");

            string response = "";
            if (request == "time")
                response = DateTime.Now.ToString("HH:mm:ss");
            else if (request == "date")
                response = DateTime.Now.ToString("yyyy-MM-dd");
            else
                response = "Некорректный запрос";

            byte[] responseBytes = Encoding.UTF8.GetBytes(response);
            await stream.WriteAsync(responseBytes, 0, responseBytes.Length);
        }
    }

}