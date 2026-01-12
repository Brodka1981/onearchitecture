using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.TECHNORAIL.MyDatacenter.SqlQueryResults
{
    public class CheckMyDatacenterServicesOwner_QueryResult
    {
        public bool IsOwner { get; set; }
        public int ServiceID { get; set; }
        public int ServiceTypeID { get; set; }
    }
}
