using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.TECHNORAIL.MyDatacenter.SqlQueryResults
{
    public class GetIpAddressDetail_QueryResult
    {
        public int IDIPAddress { get; set; }
        public string IPAddress { get; set; }
        public Nullable<int> ServiceType { get; set; }
        public int IDServer { get; set; }
        public string NomeServer { get; set; }
    }
}
