using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.TECHNORAIL.MyDatacenter.SqlQueryResults
{
    public class GetOrdersEmailInfoFromMultiOrder_QueryResult
    {
        public int NumberService { get; set; } // Number used for communications
        public int OrderID { get; set; }
        public int ServiceID { get; set; }
        public int LoginID { get; set; }
        public Enums.MyDatacenterModuleType ServiceType { get; set; }
        public string ServiceDescription { get; set; }
        public string UserName { get; set; }
        public string NetworkAddress { get; set; }
        public string IDRAC { get; set; }
        public string IPClass { get; set; }
        public bool IsVDS { get; set; }
        public int TechnorailArticleID { get; set; }
        public string BundleCode { get; set; }
        public bool IsProxmox { get; set; }
        public bool HasPleskLicense { get; set; }
        public string CloudDcsUsername { get; set; }

    }
}
