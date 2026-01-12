using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class GetServiceProductInfo_QueryResult
    {
        public int ServiceID { get; set; }
        public int ServiceType { get; set; }
        public string ServiceName { get; set; }
        public string ServiceCustomName { get; set; }
        public int TechnorailArticleID { get; set; }
    }
}
