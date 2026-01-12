using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.SDN
{
    public class SDNResource
    {
        public string CreationUserId { get; set; }
        public string ResourceId { get; set; }
        public string ResourceName { get; set; }
        public string ResourceType { get; set; }
        public string ResourcePod { get; set; }
        public int VlanId { get; set; }
        public SDNResourceStatus Status { get; set; }
        public List<SDNOperationDetails> Operations { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime DeleteDate { get; set; }
    }

    public class SDNResourceDetailsResponse
    {
        public SDNResourceDetail Resource { get; set; }
        public SDNVirtualNetworkResponse VirtualNetwork { get; set; }
    }


    public class SDNDeleteResource
    {
        public int IdSwitch { get; set; }
        public string IdVirtualNetwork { get; set; }
        public string IdResource { get; set; }

        [Obsolete]
        public string SwaasUserName { get; set; }

        public string ResourceName { get; set; }

        public string ResourceType { get; set; }

        public SDNDeleteResource()
        {

        }

        public SDNDeleteResource(int switchId, string virtualNetworkId, string resourceId, string resourceName, string resourceType)
        {
            IdSwitch = switchId;
            IdVirtualNetwork = virtualNetworkId;
            IdResource = resourceId;
            ResourceName = resourceName;
            ResourceType = resourceType;
        }

    }

    public enum SDNResourceStatus
    {
        Activating = 0,
        Active = 1,
        Deactivating = 2,
        Deactivated = 3,
        ActivationFailed = 4,
        Suspended = 5,
        Suspending = 6,
        Desuspending = 7,
        ActivationFinalization = 8,
        ActivationCanceled = 9,
        DeactivationFinalization = 10

    }

    public class SDNResourceDetail : SDNResource
    {
        public int IdServizio { get; set; }
        public string NomeServizio { get; set; }
        public MyDatacenterModuleType ModuleType { get; set; }
    }
}
