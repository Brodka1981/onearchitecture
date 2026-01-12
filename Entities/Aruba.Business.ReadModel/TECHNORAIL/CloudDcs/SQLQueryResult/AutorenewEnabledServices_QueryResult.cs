using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class AutorenewEnabledServices_QueryResult
    {
        public int ServiceId { get; set; }
        public int ServiceType { get; set; }
        public int DeviceId { get; set; }
        public int DeviceType { get; set; }
        public int AutoRenewFrequency { get; set; }

    }
}
