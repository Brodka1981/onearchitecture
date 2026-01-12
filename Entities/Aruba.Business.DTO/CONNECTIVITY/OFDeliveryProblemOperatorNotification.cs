using Aruba.Business.DTO.Enums;
using System;

namespace Aruba.Business.DTO
{
    public class OFDeliveryProblemOperatorNotification
    {
        public int ServiceId { get; set; }
        public FiberServiceEventType EventType { get; set; }
        public bool IsMigrationEvent { get; set; }
        public string ReasonCode { get; set; }
        public string ReasonMessage { get; set; }
        public string OrderCodeOLO { get; set; }
        public DateTime NotificationDate { get; set; }
        public string Note { get; set; }
        public string PinCode { get; set; }
    }
}