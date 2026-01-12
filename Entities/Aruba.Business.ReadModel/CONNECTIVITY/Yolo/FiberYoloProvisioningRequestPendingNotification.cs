using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class FiberYoloProvisioningRequestPendingNotification
    {
        public int RequestId { get; set; }
        public FiberYoloProvisioningRequestActionType RequestActionType { get; set; }
        public int FiberServiceId { get; set; }
        public FiberServiceAdditionalServiceType AdditionalServiceType { get; set; }
        public string AdditionalServiceTypeDescription { get; set; }
        public string OFResourceId { get; set; }
        public string ServiceNumber { get; set; }
        public string ResultReason { get; set; }
    }
}