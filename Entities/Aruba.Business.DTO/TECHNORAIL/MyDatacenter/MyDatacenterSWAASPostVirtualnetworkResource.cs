using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class MyDatacenterSWAASPostVirtualNetworkResource
    {

        public int IdSwitch { get; set; }

        public string IdVirtualNetwork { get; set; }
        public int IdServizio { get; set; }
        public MyDatacenterModuleType TipoServizio { get; set; }

        [Obsolete]
        public string SwaasUserName { get; set; }

        [Obsolete]
        public string POD { get; set; }

        [Obsolete]
        [StringLength(100)]
        public string ResourceName { get; set; }

        //public string CallbackUrl { get; set; }

    }

    public class MyDatacenterSWAASPostSDNVirtualNetworkResource
    {
        public string ResourceName { get; set; }
        public string ResourcePod { get; set; }
        public string CallbackUrl { get; set; }
        public string ResourceType { get; set; }
        public MyDatacenterSWAASSwitchInfo Options { get; set; }
    }


    public class MyDatacenterSWAASServiceInfo
    {
        public int IdLogin { get; set; }
        public string NomeServizio { get; set; }
    }

    public class MyDatacenterSWAASSwitchInfo
    {
        public string SwitchIP { get; set; }
        public string SwitchName { get; set; }
        public string SwitchPort { get; set; }
        public string VirtualSwitchName { get; set; }
        public string ServiceName { get; set; }

        public MyDatacenterSWAASSwitchInfo()
        {
            SwitchIP = "N.D.";
            SwitchName = "N.D.";
            SwitchPort = "N.D.";
            VirtualSwitchName = "N.D.";
            ServiceName = "N.D.";
        }
    }
}
