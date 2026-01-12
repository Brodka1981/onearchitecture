using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.TECHNORAIL.MyDatacenter.SqlQueryResults
{
    public class GetCustomerMyDataCenterProjects_QueryResult
    {
        public Nullable<int> RankIdx { get; set; }
        public Nullable<int> Idx { get; set; }
        public Nullable<int> ProjectID { get; set; }
        public string DataCenterName { get; set; }
        public string DataCenterCustomName { get; set; }
        public bool AutoRenewEnabled { get; set; }
        public DateTime CreationDate { get; set; }
        public Nullable<bool> HasExpiringServices { get; set; }
        public int ServiceCounter { get; set; }
        public string ServiceNames { get; set; }
        public bool HasUnevadedItems { get; set; }

    }
}
