using System.Net;
using System.Net.Sockets;
using System.Text;

namespace lesson_3_DZ_Server
{
    public class Program
    {
        static void Main()
        {
            UdpClient client = new UdpClient();
            client.EnableBroadcast = true;

            IPEndPoint endPoint = new IPEndPoint(IPAddress.Broadcast, 12345);

            while (true)
            {
                Console.Write("Enter notification: ");
                string message = Console.ReadLine();

                byte[] data = Encoding.UTF8.GetBytes(message);

                client.Send(data, data.Length, endPoint);
            }
        }
    }
}
