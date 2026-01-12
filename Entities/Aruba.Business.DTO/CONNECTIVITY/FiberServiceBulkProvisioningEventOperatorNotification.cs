using Aruba.Business.DTO.Enums;
using System;

namespace Aruba.Business.DTO
{
    public class FiberServiceBulkProvisioningEventOperatorNotification
    {
        public int ServiceId { get; set; }
        public string OLORequestId { get; set; }
        public FiberServiceEventType EventType { get; set; }
        public DateTime EventDate { get; set; }
        public string FileName { get; set; }
        public string Error { get; set; }
    }
}