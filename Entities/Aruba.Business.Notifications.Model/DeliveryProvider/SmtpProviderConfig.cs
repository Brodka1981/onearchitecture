using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.Notifications.Model.DeliveryProvider
{
    public class SmtpProviderConfig : IDeliveryProviderConfig
    {
        public string HostName { get; set; }
        public int? Port { get; set; }
        public string Username { get; set; }
        public SecureString Password { get; set; }
        public string Domain { get; set; }


        public string GetJson()
        {
            return JsonSerializer.ObjectToString(this);
        }

        public static SmtpProviderConfig ParseConfig(string config)
        {
            return JsonSerializer.StringToObject<SmtpProviderConfig>(config);
        }
    }
}
