using System;
using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class IPAddressInfoBase
    {
        public int IPAddressID { get; set; }
        public string IPAddress { get; set; }        
        public int ServerID { get; set; }
        public string ServerName { get; set; }
        public ServiceTypes ServiceType { get; set; }
        public CustomerAreaRDnsStatus Status { get; set; }        
	}
}
