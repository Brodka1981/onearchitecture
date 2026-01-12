using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class FiberVoiceServiceEventOperatorNotification
    {
        public int ServiceId { get; set; }
        public FiberServiceEventType EventType { get; set; }
        public DateTime EventDate { get; set; }
        public Dictionary<string, string> Parameters { get; set; }
    }
}