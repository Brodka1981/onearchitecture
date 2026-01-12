using Aruba.Business.DTO.Enums;
using System;

namespace Aruba.Business.DTO
{
    public class FiberVoiceServiceEventCustomerNotification
    {
        public int ServiceId { get; set; }
        public int? OrderId { get; set; }
        public FiberServiceEventType EventType { get; set; }
        public DateTime EventDate { get; set; }
        public string EventId { get; set; }
    }
}