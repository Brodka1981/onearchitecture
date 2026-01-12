using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Helpers.SDN.Models.InternalModels.Requests
{
    public class SDNVirtualNetwork
    {
        public string FriendlyName { get; set; }
        public string Region { get; set; }
        public string CallbackUrl { get; set; }

        public SDNVirtualNetwork() { }

        public SDNVirtualNetwork(string friendlyName, string region, string callbackUrl)
        {
            FriendlyName = friendlyName;
            Region = region;
            CallbackUrl = callbackUrl;
        }
    }
}
