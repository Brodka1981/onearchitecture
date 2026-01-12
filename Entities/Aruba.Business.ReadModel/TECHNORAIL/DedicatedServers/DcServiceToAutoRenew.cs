using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class DcServiceToAutoRenew
    {
        public DcServiceType ServiceType { get; set; }
        public int ServiceId { get; set; }
        public DateTime ExpireDate { get; set; }
        public int FrequencyDuration { get; set; }
        public int? OrderIdNotPaid { get; set; }
        public string ServiceName { get; set; }
        public string UserName { get; set; }
        public int CustomerId { get; set; }
        public DeviceType DeviceType { get; set; }
    }
}
