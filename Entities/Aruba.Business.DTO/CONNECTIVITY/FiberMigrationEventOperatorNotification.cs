using Aruba.Business.DTO.Enums;
using System;

namespace Aruba.Business.DTO
{
    public class FiberMigrationEventOperatorNotification
    {
        public int MigrationId { get; set; }
        public FiberServiceEventType EventType { get; set; }
        public DateTime NotificationDate { get; set; }
        public string ReasonMessage { get; set; }
    }
}