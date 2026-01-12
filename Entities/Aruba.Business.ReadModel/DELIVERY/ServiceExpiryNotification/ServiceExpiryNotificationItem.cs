using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class ServiceExpiryNotificationItem
    {
        public string Destination { get; set; }
        public List<ServiceToNotify> Services { get; set; }
        public int IdAnagrafica { get; set; }
    }
}
