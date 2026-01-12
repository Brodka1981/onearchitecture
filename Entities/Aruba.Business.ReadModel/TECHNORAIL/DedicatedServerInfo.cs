using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class DedicatedServerInfo
    {
        public int LinkID { get; set; }
        public string ServerName { get; set; }
        public int? OrderID { get; set; }
        public string ServiceName { get; set; }
        public bool Renewable { get; set; }
    }
}
