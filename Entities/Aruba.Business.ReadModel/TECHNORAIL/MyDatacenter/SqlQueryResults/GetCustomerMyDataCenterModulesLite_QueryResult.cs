using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.TECHNORAIL.MyDatacenter.SqlQueryResults
{
    public class GetCustomerMyDataCenterModulesLite_QueryResult
    {
        public Nullable<int> ModuleID { get; set; }
        public string ModuleName { get; set; }
        public string ModuleCustomName { get; set; }
        public Nullable<int> ModuleType { get; set; }
        public Nullable<System.DateTime> Activationdate { get; set; }
        public Nullable<System.DateTime> ExpirationDate { get; set; }
    }
}
