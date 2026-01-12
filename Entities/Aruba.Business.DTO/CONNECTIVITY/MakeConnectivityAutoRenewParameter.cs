using System;

namespace Aruba.Business.DTO
{
    public class MakeConnectivityAutoRenewParameter
    {
        public int ServiceId { get; set; }
        public int? OrderIdRenew { get; set; }
        public DateTime NextRenewDate { get; set; }
        public bool AutoPayOrder { get; set; }
        public DateTime AutoPayRetryUntilDate { get; set; }
        public int RenewJobId { get; set; }
        public bool IsProlongationOnly { get; set; }
        public int? EInvoicingOrderQueueItemId { get; set; }
    }
}
