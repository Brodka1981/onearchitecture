using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.TECHNORAIL.MyDatacenter.SqlQueryResults
{
    public class GetMyDatacenterOrderDataForUpgradeNotification_QueryResult
    {
        public int ServiceID { get; set; }
        public Enums.MyDatacenterModuleType ServiceType { get; set; }
        public string ServiceName { get; set; }
        public string Login { get; set; }
        public string Email { get; set; }
        public string Nome { get; set; }
        public string CognomeRs { get; set; }
        public string CommLanguage { get; set; }
        public string IDMultiordine { get; set; }

    }
}
