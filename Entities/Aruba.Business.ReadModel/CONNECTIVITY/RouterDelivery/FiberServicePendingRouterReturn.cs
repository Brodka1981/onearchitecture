using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Business.ReadModel
{
    public class FiberServicePendingRouterReturn
    {
        public int RouterReturnId { get; set; }
        public FiberServiceWorkOrderStatus RouterReturnStatus { get; set; }
        public int ChangeNumber { get; set; }
        public DateTime? PickupScheduledOnUtc { get; set; }
        public int ServiceId { get; set; }
        public int? OrderId { get; set; }
        public int WorkOrderId { get; set; }
        public DateTime DeactivationRequestedOnUtc { get; set; }
        public bool IsReminderSend { get; set; }
    }
}