using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Helpers.SDN.Models.InternalModels.Requests
{
    public class SDNVirtualNetworkResource
    {
        public string ResourceName { get; set; }
        public string ResourcePod { get; set; }
        public string CallbackUrl { get; set; }
        public string ResourceType { get; set; }
        public SDNSWAASSwitchInfo Options { get; set; }

    }
}
