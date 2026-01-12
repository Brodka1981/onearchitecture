using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.TECHNORAIL.MyDatacenter.SqlQueryResults
{
    public class GetCustomerMyDatacenterModules_QueryResult
    {
        public Nullable<int> RankIdx { get; set; }
        public Nullable<int> Idx { get; set; }
        public Nullable<int> Id { get; set; }
        public Nullable<int> ModuleTypeId { get; set; }
        public Nullable<int> StatusTypeId { get; set; }
        public string ModuleName { get; set; }
        public string ModuleCustomName { get; set; }
        public string ProductName { get; set; }
        public Nullable<System.DateTime> ActivationDate { get; set; }
        public Nullable<System.DateTime> ExpiringDate { get; set; }
        public string ModeSetting { get; set; }
        public string IncludedInDataCenters { get; set; }
        public Nullable<bool> EnabledAutorenew { get; set; }
        public Nullable<decimal> UnitPrice { get; set; }
        public string ServerHardDisk { get; set; }
        public string ServerCPU { get; set; }
        public string ServerRAM { get; set; }
        public string ServerDataCenter { get; set; }
        public string ServerIPAddress { get; set; }
        public Nullable<System.DateTime> FirstOrderDate { get; set; }
        public Nullable<int> MainArticleId { get; set; }
        public string ServerVDSSize { get; set; }
        public Nullable<bool> HasUnevadedItems { get; set; }
    }
}
