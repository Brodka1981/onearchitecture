using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Helpers.SDN.Models.InternalModels.Requests
{
    public class SDNDeleteResource
    {
        public string CallbackUrl { get; set; }
        public SDNSWAASSwitchInfo Options { get; set; }

    }
}
