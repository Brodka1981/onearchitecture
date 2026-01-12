using Aruba.Business.DTO.Enums;
using System;

namespace Aruba.Business.DTO
{
    public class FiberGenericEventOperatorNotification
    {
        public int ServiceId { get; set; }
        public FiberServiceEventType EventType { get; set; }
        public DateTime EventDate { get; set; }
    }
}