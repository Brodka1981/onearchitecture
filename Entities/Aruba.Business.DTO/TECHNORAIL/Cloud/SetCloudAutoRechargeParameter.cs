using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class SetCloudAutoRechargeParameter
    {
        public int CloudComputingId { get; set; }
        public bool? EnableAutoRecharge { get; set; }
        public decimal? CreditThreshold { get; set; }
        public decimal? CreditToRecharge { get; set; }
        public int? DeviceId { get; set; }
        public DeviceType? DeviceType { get; set; }
    }
}
