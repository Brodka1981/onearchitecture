using Aruba.Business.ReadModel.Enums;
using System;
namespace Aruba.Business.ReadModel
{
    public class FiberServiceEmptyInterventionGetPinResponse
    {
        public int Id { get; set; }
        public string Pin { get; set; }
        public int? ServiceId { get; set; }
        public DateTime CreationDateUtc { get; set; }
        public string OrderCodeOlo { get; set; }
        public int? NotificationOperationId { get; set; }
        public FiberServiceEventType? NotificationEventType { get; set; }
        public string NotificationReasonCode { get; set; }
        public string NotificationReasonMessage { get; set; }
        public FiberServiceEmptyInterventionPinStatuses Status { get; set; }
        public string OperatorReason { get; set; }
        public string OperatorName { get; set; }
        public int? OrderId { get; set; }
        public DateTime? OrderCreationDateUtc { get; set; }
    }
}