using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class FiberServiceVoiceRechargeRequest
    {
        public int ServiceId { get; set; }
        public DeviceType PaymentDeviceType { get; set; }
        public int PaymentDeviceId { get; set; }
        public decimal Amount { get; set; }
        public string RequestId { get; set; } 
    }
}
