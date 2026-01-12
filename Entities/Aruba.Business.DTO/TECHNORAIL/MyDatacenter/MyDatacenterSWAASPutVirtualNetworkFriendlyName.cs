using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class MyDatacenterSWAASPutVirtualNetworkFriendlyName
    {
        public string FriendlyName { get; set; }
        public int IdSwitch { get; set; }
        public string IdVirtualNetwork { get; set; }
    }

    public class MyDatacenterSWAASVirtualNetworkFriendlyName
    {
        public string FriendlyName { get; set; }
    }
}
