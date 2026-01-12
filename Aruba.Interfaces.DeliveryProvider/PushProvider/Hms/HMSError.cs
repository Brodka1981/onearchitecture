using Aruba.Interfaces.DeliveryProvider.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.DeliveryProvider.PushProvider.HMS
{
    public class HMSError : DeliveryProviderError
    {
        public string Code { get; set; }
        public string Message { get; set; }
    }
}
