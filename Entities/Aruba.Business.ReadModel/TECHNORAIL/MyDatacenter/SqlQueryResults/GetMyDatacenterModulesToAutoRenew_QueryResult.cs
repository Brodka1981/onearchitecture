using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.TECHNORAIL.MyDatacenter.SqlQueryResults
{
    public class GetMyDatacenterModulesToAutoRenew_QueryResult
    {
        public int ServiceType { get; set; }
        public int ServiceId { get; set; }
        public Nullable<System.DateTime> ExpireDate { get; set; }
        public Nullable<int> AutoRenewFrequencyDuration { get; set; }
        public Nullable<int> OrderIdNotPaid { get; set; }
        public string ServiceName { get; set; }
        public string UserName { get; set; }
        public Nullable<int> CustomerId { get; set; }
        public int DeviceType { get; set; }
        public string CloudDcsUsername { get; set; }
    }
}
