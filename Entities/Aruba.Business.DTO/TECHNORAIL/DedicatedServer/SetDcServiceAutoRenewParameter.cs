using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class SetDcServiceAutoRenewParameter
    {
        public DcServiceType ServiceType { get; set; }
        public int ServiceId { get; set; }
        public bool? EnableAutoRenew { get; set; }
        public int? FrequencyDuration { get; set; }        
        public int? DeviceId { get; set; }
        public DeviceType? DeviceType { get; set; }
        public string OrderId { get; set; }
    }
}
