using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.TECHNORAIL.CloudDcs.SQLQueryResults
{
    public class CloudDcsServiceWithRegion_QueryResult
    {
        public int ServiceId { get; set; }
        public int ServiceType { get; set; }
        public string ServiceName { get; set; }
        public string CustomServiceName { get; set; }
        public string Region { get; set; }
    }
}
