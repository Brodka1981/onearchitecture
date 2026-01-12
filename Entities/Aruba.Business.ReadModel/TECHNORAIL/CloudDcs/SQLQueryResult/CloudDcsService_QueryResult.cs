using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.TECHNORAIL.CloudDcs.SQLQueryResults
{
    public class CloudDcsService_QueryResult
    {
        public int ServiceID { get; set; }
        public int ServiceType { get; set; }
        public string ServiceName { get; set; }
        public string ServiceCustomName { get; set; }
        public int? AutoRenewFrequency { get; set; }
        public bool AutoRenewEnabled { get; set; }
        public DateTime? ExpiringDate { get; set; }
        public bool Active { get; set; }
        public int? DeviceId { get; set; }
        public int? DeviceType { get; set; }

    }
}
