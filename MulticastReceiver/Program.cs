using System.Net;
using System.Net.Sockets;
using System.Text;

namespace MulticastReceiver
{
    public enum MessageType
    {
        Startap,
        Pominalnaya,
        Lybimaya,
        Ekstrenaya
    }

    public class Program
    {
        static void Main(string[] args)
        {
            string multicastIpStr = "229.0.0.222";
            IPAddress multicastIp = IPAddress.Parse(multicastIpStr);
            int port = 9050;

            Console.WriteLine("Выберите любимые типы вашей чекушки ♥:");

            Console.Write("Хотите Стартап? (y/n): ");
            bool news = Console.ReadLine().ToLower() == "y";

            Console.Write("Хотите Поминальную? (y/n): ");
            bool reminder = Console.ReadLine().ToLower() == "y";

            Console.Write("Хотите Любительскую? (y/n): ");
            bool entertainment = Console.ReadLine().ToLower() == "y";

            List<MessageType> subscriptions = new List<MessageType>();

            if (news)
                subscriptions.Add(MessageType.Startap);

            if (reminder)
                subscriptions.Add(MessageType.Pominalnaya);

            if (entertainment)
                subscriptions.Add(MessageType.Lybimaya);

            using UdpClient receiver = new UdpClient(port);

            receiver.JoinMulticastGroup(multicastIp);

            IPEndPoint remoteEp = new IPEndPoint(IPAddress.Any, 0);

            Console.WriteLine($"\nПримник запущен на порту {port}...");

            while (true)
            {
                byte[] buffer = receiver.Receive(ref remoteEp);

                string fullMessage = Encoding.UTF8.GetString(buffer);

                string[] parts = fullMessage.Split('|');

                if (parts.Length != 2)
                    continue;

                MessageType type = Enum.Parse<MessageType>(parts[0]);

                string text = parts[1];

                if (type == MessageType.Ekstrenaya)
                {
                    Console.ForegroundColor = ConsoleColor.Red;

                    Console.WriteLine($"\n[ЭКСТРЕННАЯ ЧЕКУШКА] {text}");

                    Console.ResetColor();

                    continue;
                }

                if (subscriptions.Contains(type))
                {
                    Console.WriteLine($"\n[{type}] {text}");
                }
            }
        }
    }
}