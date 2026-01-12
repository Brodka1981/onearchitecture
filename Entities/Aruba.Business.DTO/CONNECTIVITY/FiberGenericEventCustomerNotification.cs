using Aruba.Business.DTO.Enums;
using System;

namespace Aruba.Business.DTO
{
    public class FiberGenericEventCustomerNotification
    {
        public int ServiceId { get; set; }
        public int? OrderId { get; set; }
        public FiberServiceEventType EventType { get; set; }
        public DateTime? EventDate { get; set; }
        public string EventId { get; set; }
        public string ReasonCode { get; set; }
        public DateTime? ActivationAppointmentDate { get; set; }
        public bool ForceNotification { get; set; }
    }
}