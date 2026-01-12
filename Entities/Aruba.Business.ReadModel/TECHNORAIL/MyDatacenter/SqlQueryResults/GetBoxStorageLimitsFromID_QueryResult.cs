using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.TECHNORAIL.MyDatacenter.SqlQueryResults
{
    public class GetBoxStorageLimitsFromID_QueryResult
    {
        public string NomeBoxStorage {  get; set; }
        public int MaxSnapshots { get; set; }
        public int MaxDatasets { get; set; }
        public bool IncludeReplica { get; set; }
    }
}
