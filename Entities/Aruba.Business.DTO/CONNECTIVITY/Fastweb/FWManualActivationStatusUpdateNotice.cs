using Aruba.Business.DTO.Enums;
using System;

namespace Aruba.Business.DTO
{
    public class FWManualActivationStatusUpdateNotice
    {
        public int ServiceId { get; set; }
        public FiberServiceEventType EventType { get; set; }
        public DateTime? ActivationAppointmentDate { get; set; }
    }
}