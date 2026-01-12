
using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Business.ReadModel.Voucher
{
    public class VoucherDiscountUsedResult
    {
        public Guid UseID { get; set; }

        public string DiscountUsedMessage { get; set; }
        public VoucherUsedFailedReason? DiscountUsedFailedReason { get; set; }
    }
}
