using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CloudDcsAutorenewEnabledService
    {
        public int ServiceId { get; set; }
        public Enums.MyDatacenterModuleType ServiceType { get; set; }
        public int DeviceId { get; set; }
        public Enums.DeviceType DeviceType { get; set; }
        public int AutoRenewFrequency { get; set; }

    }
}
