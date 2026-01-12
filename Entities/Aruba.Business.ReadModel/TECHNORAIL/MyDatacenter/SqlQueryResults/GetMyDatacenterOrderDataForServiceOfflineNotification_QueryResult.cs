using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.TECHNORAIL.MyDatacenter.SqlQueryResults
{
    public class GetMyDatacenterOrderDataForServiceOfflineNotification_QueryResult
    {
        public int ServiceID { get; set; }
        public DateTime DataScadenza { get; set; }
        public string ServiceType { get; set; }
        public string ServiceName { get; set; }
        public string Login { get; set; }
        public string Email { get; set; }
        public string Nome { get; set; }
        public string CognomeRs { get; set; }
        public int OrderID { get; set; }
        public string MultiOrderID { get; set; }
        public string CommLanguage { get; set; }



    }
}
