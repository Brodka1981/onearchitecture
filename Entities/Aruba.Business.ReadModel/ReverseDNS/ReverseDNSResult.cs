using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.ReverseDNS
{
    public class ReverseDNSResult
    {
        public string IPAddress { get; set; }
        public Enums.MyDatacenterIPAddressType IPType { get; set; }
        public string[] HostNames { get; set; }
        public Enums.ReverseDnsStatuses StatusID { get; set; }
    }
}