using System;

namespace Aruba.Business.DTO
{
    public class FiberUnpaidRenewOperatorNotification
    {
        public int ServiceId { get; set; }
        public int OrderId { get; set; }
        public string ProcessingSessionId { get; set; }
    }
}