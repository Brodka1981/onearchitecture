using Aruba.Business.DTO.Enums;
using System;

namespace Aruba.Business.DTO
{
    public class FiberServiceStopGoParameters
    {
        public FiberServiceEventType EventType { get; set; }
        public int ServiceId { get; set; }
        public int? OrderId { get; set; }
        public string EventId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? RenewContractDate { get; set; }
        public bool SendSMS { get; set; }
        public bool SendEmail { get; set; }
    }
}
