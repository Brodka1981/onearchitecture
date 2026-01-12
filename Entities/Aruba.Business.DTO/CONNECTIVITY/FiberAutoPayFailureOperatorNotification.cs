using System;

namespace Aruba.Business.DTO
{
    public class FiberAutoPayFailureOperatorNotification
    {
        public int ServiceId { get; set; }
        public int OrderId { get; set; }
        public DateTime ExpirationDate { get; set; }
    }
}