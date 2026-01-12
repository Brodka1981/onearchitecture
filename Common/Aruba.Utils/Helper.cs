using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Aruba
{
    public class Helper
    {
        public static string GetLocalIPAddress()
        {
            try
            {
                IPHostEntry host;
                string localIP = "";
                host = Dns.GetHostEntry(Dns.GetHostName());
                foreach (IPAddress ip in host.AddressList)
                {
                    if (ip.AddressFamily == AddressFamily.InterNetwork)
                    {
                        localIP = ip.ToString();
                        break;
                    }
                }
                return localIP;
            }
            catch
            {
                return "127.0.0.1";
            }
        }

        public static string GetLocalHostName()
        {
            try
            {
                var host = Dns.GetHostName();
                return host;
            }
            catch
            {
                return "localhost";
            }
        }

        public static T DeepCopyObject<T>(T source)
        {
            // Don't serialize a null object, simply return the default for that object
            if (Object.ReferenceEquals(source, null))
            {
                return default(T);
            }

            var stringObject = JsonSerializer.ObjectToString<T>(source);
            return JsonSerializer.StringToObject<T>(stringObject);
        }
    }
}
