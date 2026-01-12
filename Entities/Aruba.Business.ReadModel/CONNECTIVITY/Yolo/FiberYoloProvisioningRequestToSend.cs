using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Business.ReadModel
{
    public class FiberYoloProvisioningRequestToSend
    {
        public int RequestId { get; set; }
        public int FiberServiceId { get; set; }
        public int CustomerId { get; set; }
        public string Login { get; set; }
        public int AdditionalServiceId { get; set; }
        public FiberServiceAdditionalServiceType AdditionalServiceType { get; set; }
        public int WorkOrderId { get; set; }
        public FiberServiceWorkOrderType WorkOrderType { get; set; }
        public ServiceStatuses ServiceStatus { get; set; }
        public string ServiceNumber { get; set; }
        public FiberYoloProvisioningRequestActionType ActionType { get; set; }
        public string ActionTypeCode { get; set; }
        public DateTime ActionDate { get; set; }
        public DateTime? ProcessingDate { get; set; }
        public string BatchId { get; set; }
    }
}