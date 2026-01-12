using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CloudDcsReverseDns
    {
        public int IPAddressId { get; set; }
        public string IPAddress {  get; set; }
        public string CustomName { get; set; }
        public Enums.CustomerAreaRDnsStatus Status { get; set; }
        public int ReversDNSCount { get; set; }

        public List<string> Hosts { get; set; }
        public Enums.CloudDcsIPAddressType IPType { get; set; }

        public CloudDcsReverseDns() { }
    }
}
