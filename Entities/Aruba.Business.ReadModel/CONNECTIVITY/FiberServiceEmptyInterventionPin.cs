using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceEmptyInterventionPin
    {
        public int FiberServiceEmptyInterventionId { get; set; }
        public string Pin { get; set; }
        public int ServiceId { get; set; }
        public int FiberServiceWorkOrderId { get; set; }
        public string OrderCodeOLO { get; set; }
        public DateTime CreationDateUtc { get; set; }
        public string CreatedBy { get; set; }
        public FiberServiceEmptyInterventionPinStatuses FiberServiceEmptyInterventionStatusId { get; set; }
        public string OperatorReason { get; set; }
        public int? OrderId { get; set; }
        public DateTime? OrderCreationDateUtc { get; set; }
        public int? FiberServiceOperationId { get; set; }
        public string RequestNotificationId { get; set; }
        public string RequestReasonCode { get; set; }
        public string RequestReasonMessage { get; set; }
        public FiberServiceEventType? FiberServiceEventTypeId { get; set; }
    }
}
