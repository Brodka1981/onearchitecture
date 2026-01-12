using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Helpers.SDN.Models
{
    public class SDNSWAASSwitchInfo
    {
        public string SwitchIP { get; set; }
        public string SwitchName { get; set; }
        public string SwitchPort { get; set; }
        public string VirtualSwitchName { get; set; }
        public string ServiceName { get; set; }

        public SDNSWAASSwitchInfo()
        {
            SwitchIP = "N.D.";
            SwitchName = "N.D.";
            SwitchPort = "N.D.";
            VirtualSwitchName = "N.D.";
            ServiceName = "N.D.";
        }

        public SDNSWAASSwitchInfo(string switchIP, string switchName, string switchPort, string virtualSwitchName, string serviceName)
        {
            SwitchIP = switchIP;
            SwitchName = switchName;
            SwitchPort = switchPort;
            VirtualSwitchName = virtualSwitchName;
            ServiceName = serviceName;
        }
    }
}
