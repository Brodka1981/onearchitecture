using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CloudDcsSwaasCreateVirtualNetworkResource
    {
        public int Id { get; set; }
        public string VirtualNetworkId { get; set; }

        public CloudDcsServiceIdentifier ServiceToConnect { get; set; }

        //[StringLength(100)]
        //public string ResourceName { get; set; }

        // public string SwaasUserName { get; set; }
        // public string POD { get; set; }

        public MyDatacenterSWAASPostVirtualNetworkResource ToMyDatacenterParameter()
        {
            var serviceToConnect = ServiceToConnect.ToMyDatacenterModuleIdentifier();
            var result = new MyDatacenterSWAASPostVirtualNetworkResource()
            {
                IdSwitch = Id,
                IdVirtualNetwork = VirtualNetworkId,
                IdServizio = serviceToConnect.ModuleId,
                TipoServizio = serviceToConnect.ModuleType,

                //SwaasUserName = swaasUsername,
                //POD = string.Empty,
                //ResourceName = switchName,

            };

            return result;

        }
    }
}
