using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Aruba.Business.DTO
{
    public class DevicePaymentInternal : DevicePayment
    {
        public string CerberoToken { get; set; }
    }
}
