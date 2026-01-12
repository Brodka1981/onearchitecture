using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class FiberYoloProvisioningRequestPendingResult
    {
        public int RequestId { get; set; }
        public int FiberServiceId { get; set; }
        public int AdditionalServiceId { get; set; }
        public FiberServiceAdditionalServiceType AdditionalServiceType { get; set; }
        public int WorkOrderId { get; set; }
        public FiberServiceWorkOrderType WorkOrderType { get; set; }
        public ServiceStatuses ServiceStatus { get; set; }
        public string ServiceNumber { get; set; }
        public FiberYoloProvisioningRequestActionType ActionType { get; set; }
    }
}