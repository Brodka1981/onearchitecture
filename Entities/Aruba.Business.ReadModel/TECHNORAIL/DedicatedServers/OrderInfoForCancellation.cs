using System;

namespace Aruba.Business.ReadModel
{
    public class OrderInfoForCancellation
    {
        public int RegisterId { get; set; }
        public int? PaymentId { get; set; }
        public DateTime? ActivationDate { get; set; }
        public bool Cancelled { get; set; }
    }
}