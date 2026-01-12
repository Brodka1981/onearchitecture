using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class FiberServiceVoicePayRechargeRequestParameters
    {
        public int ServiceId { get; set; }
        public int OrderId { get; set; }
        public int PaymentDeviceType { get; set; }
        public int PaymentDeviceId { get; set; }
    }
}
