using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class FiberServicePendingRouterDelivery
    {
        public int ServiceId { get; set; }
        public int WorkOrderId { get; set; }
        public string WorkOrderCode { get; set; }
        public FiberServiceWorkOrderType WorkOrderType { get; set; }
        public FiberServiceWorkOrderStatus WorkOrderStatus { get; set; }
        public int? DeliverySdoNotifyOperationId { get; set; }
        public int? DeliverySdoNotifyProcessingAttempt { get; set; }
        public string DeliverySdoNotifyIssueKey { get; set; }
        public int? ReturnSdoNotifyOperationId { get; set; }
        public int? ReturnSdoNotifyProcessingAttempt { get; set; }
        public string ReturnSdoNotifyIssueKey { get; set; }
    }
}