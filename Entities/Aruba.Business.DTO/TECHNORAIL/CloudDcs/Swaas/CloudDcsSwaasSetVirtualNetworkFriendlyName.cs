using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CloudDcsSwaasSetVirtualNetworkFriendlyName
    {
        public string FriendlyName { get; set; }
        public int Id { get; set; }
        public string VirtualNetworkId { get; set; }

        public MyDatacenterSWAASPutVirtualNetworkFriendlyName ToMyDatacenterParameter()
        {
            var result = new MyDatacenterSWAASPutVirtualNetworkFriendlyName()
            {
                IdSwitch = Id,
                FriendlyName = FriendlyName,
                IdVirtualNetwork = VirtualNetworkId,
            };

            return result;

        }
    }
}
