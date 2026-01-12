using System;

namespace Aruba.Business.ReadModel
{
    public class FiberOrderInfo
    {
        public int OrderId { get; set; }
        public int ServiceId { get; set; }
        public int? PaymentId { get; set; }
        public bool IsCanceled { get; set; }
        public bool IsDelivered { get; set; }
        public bool IsRenew { get; set; }
        public bool IsPaid { get; set; }
        public bool IsPaymentSet { get; set; }
        public bool IsSddPaymentInProgress { get; set; }
        public bool IsAnySddPaymentIssued { get; set; }
        public DateTime OrderDate { get; set; }
    }
}