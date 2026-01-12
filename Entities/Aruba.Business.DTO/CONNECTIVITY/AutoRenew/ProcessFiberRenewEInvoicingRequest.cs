namespace Aruba.Business.DTO
{
    public class ProcessFiberRenewEInvoicingRequest
    {
        public int EInvoicingOrderQueueItemId { get; set; }
        public int ServiceId { get; set; }
        public int OrderId { get; set; }
        public bool IsRetry { get; set; }
    }
}