using System.Net;
using System.Net.Sockets;
using System.Text;

namespace MulticastSender
{
    public enum MessageType
    {
        Startap,
        Pominalnaya,
        Lybimaya,
        Esktrenaya
    }

    public class Program
    {
        static void Main(string[] args)
        {
            string multicastIpStr = "229.0.0.222";
            IPAddress multicastIp = IPAddress.Parse(multicastIpStr);
            int port = 9050;

            using UdpClient sender = new UdpClient();
            IPEndPoint groupEp = new IPEndPoint(multicastIp, port);

            while (true)
            {
                Console.WriteLine("\nВыберите тип чекушки:");
                Console.WriteLine("1 - Стартап (40-50°)");
                Console.WriteLine("2 - Поминальная (60-70°)");
                Console.WriteLine("3 - Любимая (80-90°)");
                Console.WriteLine("4 - Экстренная (90-100°!)");

                string choice = Console.ReadLine();

                MessageType type;

                switch (choice)
                {
                    case "1":
                        type = MessageType.Startap;
                        break;

                    case "2":
                        type = MessageType.Pominalnaya;
                        break;

                    case "3":
                        type = MessageType.Lybimaya;
                        break;

                    case "4":
                        type = MessageType.Esktrenaya;
                        break;

                    default:
                        Console.WriteLine("Неправильный ввод!");
                        continue;
                }

                Console.Write("Введите сообщение для чекушки: ");
                string text = Console.ReadLine();

                string message = $"{type} | {text}";

                byte[] data = Encoding.UTF8.GetBytes(message);

                sender.Send(data, data.Length, groupEp);

                Console.WriteLine("Сообщение отправлено.");
            }
        }
    }
}