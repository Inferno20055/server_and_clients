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
        string serverIp = "127.0.0.1";
        int port = 12345;
        //задание 1 клиент 
        /*using (var client = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp))
        {
            try
            {
                await client.ConnectAsync(new IPEndPoint(IPAddress.Parse(serverIp), port));

                using (var networkStream = new NetworkStream(client))
                {
                    string message = "Привет, сервер!";
                    byte[] messageBytes = Encoding.UTF8.GetBytes(message);

                    await networkStream.WriteAsync(messageBytes, 0, messageBytes.Length);

                    byte[] buffer = new byte[1024];
                    int bytesReceived = await networkStream.ReadAsync(buffer, 0, buffer.Length);
                    string response = Encoding.UTF8.GetString(buffer, 0, bytesReceived);

                    WriteLine($"В {DateTime.Now:HH:mm} от {serverIp} получена строка: {response}");
                }
            }
            catch (Exception ex)
            {
                WriteLine($"Ошибка: {ex.Message}");
            }
            finally
            {
                if (client.Connected)
                {
                    client.Shutdown(SocketShutdown.Both);
                    client.Close();
                }
            }
        }*/
        WriteLine("Введите 'time' для получения времени или 'date' для даты:");
        string request = ReadLine();
        using (TcpClient client = new TcpClient())
        {
            await client.ConnectAsync(serverIp, port);
            NetworkStream stream = client.GetStream();

            byte[] requestBytes = Encoding.UTF8.GetBytes(request);
            await stream.WriteAsync(requestBytes, 0, requestBytes.Length);

            byte[] buffer = new byte[1024];
            int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
            string response = Encoding.UTF8.GetString(buffer, 0, bytesRead);

            WriteLine($"Ответ сервера: {response}");
        }
    }

}