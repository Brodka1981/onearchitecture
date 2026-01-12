using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.TECHNORAIL.MyDatacenter.SqlQueryResults
{
    public class GetAutoRenewModulesFromMultiOrder_QueryResult
    {
        public Nullable<int> IDCollegamento { get; set; }
        public Nullable<int> ModuleType { get; set; }
        public Nullable<bool> AutoRenew { get; set; }
        public Nullable<int> DeviceID { get; set; }
        public Nullable<int> Durata { get; set; }
    }
}
