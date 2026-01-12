using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceRenewJob
    {
        public int RenewJobId { get; set; }
        public int ServiceId { get; set; }
        public DateTime ExpireDate { get; set; }
        public int FrequencyDuration { get; set; }
        public int? PendingRenewOrderId { get; set; }
        public FiberServiceOrderCustomerType OrderCustomerType { get; set; }
        public int? EInvoicingOrderQueueItemId { get; set; }
    }
}