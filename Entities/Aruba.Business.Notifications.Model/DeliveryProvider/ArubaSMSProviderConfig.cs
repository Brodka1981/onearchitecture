using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.Notifications.Model.DeliveryProvider
{
    public class ArubaSMSProviderConfig : IDeliveryProviderConfig
    {
        public string ServiceURL { get; set; }
        public string Username { get; set; }
        public SecureString Password { get; set; }


        public string GetJson()
        {
            return JsonSerializer.ObjectToString(this);
        }

        public static ArubaSMSProviderConfig ParseConfig(string config)
        {
            return JsonSerializer.StringToObject<ArubaSMSProviderConfig>(config);
        }
    }
}
