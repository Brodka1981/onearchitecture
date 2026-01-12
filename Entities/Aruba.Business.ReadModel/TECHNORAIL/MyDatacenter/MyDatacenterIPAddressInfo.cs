using Aruba.Business.ReadModel.Enums;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class MyDatacenterIPAddressInfo
    {
        public int IPAddressID { get; set; }
        public string IPAddress { get; set; }
        public string CustomName { get; set; }
        public ServiceTypes ServiceType { get; set; }
        public CustomerAreaRDnsStatus Status { get; set; }
        public List<string> Hosts { get; set; }
        public int ReversDNSCount { get; set; }
        public MyDatacenterIPAddressType IPType { get; set; }

    }
}
