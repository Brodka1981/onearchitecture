using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceIpProvisioningState
    {
        public ServiceStatuses StaticIpv4ServiceStatus { get; set; }
        public int? StaticIpv4AdditionalServiceId { get; set; }
        public ServiceStatuses StaticIpv6ServiceStatus { get; set; }
        public int? StaticIpv6AdditionalServiceId { get; set; }
        public bool IsCgnatEnabled { get; set; }
        public int? CgnatPendingWorkOrderId { get; set; }
        public FiberServiceWorkOrderStatus? CgnatPendingWorkOrderStatus { get; set; }
    }
}