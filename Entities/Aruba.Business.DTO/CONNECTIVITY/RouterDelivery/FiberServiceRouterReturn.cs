using System;

namespace Aruba.Business.DTO
{
    public class FiberServiceRouterReturn
    {
        public int? RouterReturnOrderId { get; set; }
        public string PickupCode { get; set; }
        public DateTime? PickupScheduledOnUtc { get; set; }
        public DateTime? ReturnedOnUtc { get; set; }
        public bool IsCustomerUnreachable { get; set; }
    }
}