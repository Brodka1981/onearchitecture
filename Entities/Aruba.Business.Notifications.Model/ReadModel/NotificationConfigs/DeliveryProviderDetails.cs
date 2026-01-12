using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.Notifications.Model.ReadModel
{
    public class DeliveryProviderDetails
        : DeliveryProvider
    {
        public string ProviderConfig { get; set; }
    }
}
