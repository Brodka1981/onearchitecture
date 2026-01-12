using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.TECHNORAIL.MyDatacenter.SqlQueryResults
{
    public class GetCloudDCSBundles_QueryResult
    {
        public Nullable<int> RankIdx { get; set; }
        public int MyDatacenterProjectBundleId { get; set; }
        public string MyDatacenterProjectBundleCode { get; set; }
        public string MyDatacenterProjectBundleDescription { get; set; }

    }
}
