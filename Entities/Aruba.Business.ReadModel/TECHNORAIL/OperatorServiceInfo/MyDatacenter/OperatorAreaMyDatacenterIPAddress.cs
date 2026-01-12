using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.TECHNORAIL.OperatorServiceInfo
{
    public class OperatorAreaMyDatacenterIPAddress
    {
        public int IPAddressID { get; set; }
        public string IPAddress { get; set; }
        public bool Primary { get; set; }
        public bool Firewall { get; set; }
        public bool RemoteControl { get; set; }

        public bool ToBeRevoked { get; set; }

        public OperatorAreaMyDatacenterIPAddress() 
        {
            Primary = false;
            Firewall = false;
            RemoteControl = false;
            ToBeRevoked = false;
        }

        public OperatorAreaMyDatacenterIPAddress(Technorail.DAL.USP_OperatorArea_GetServiceDetail_Result dbService)
        {
            IPAddressID = dbService.IPAddressID.Value;
            IPAddress = dbService.IPAddress;
            Primary = dbService.IPPrimaryFlag ?? false;
            Firewall = dbService.IPFirewallFlag ?? false;
            RemoteControl = dbService.IPRemoteControlFlag ?? false;
            ToBeRevoked = dbService.IPToBeRevokedFlag ?? false;
        }
    }
}
