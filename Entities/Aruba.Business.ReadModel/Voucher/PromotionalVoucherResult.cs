using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel.Voucher
{
    public class PromotionalVoucherResult
    {
        public PromotionalVoucherResult()
        {
            this.PromotionalVouchers = new List<PromotionalVoucher>();
        }
        public List<PromotionalVoucher> PromotionalVouchers { get; set; }

        public class PromotionalVoucher
        {
            public string RefCode { get; set; }

            public int Id { get; set; }
            public string Code { get; set; }
            public int DiscountTypeID { get; set; }
            public decimal DiscountValue { get; set; }
            public int? MaxNumberOfUses { get; set; }
            public DateTime? ValidityBeginUtc { get; set; }
            public DateTime? ValidityEndUtc { get; set; }
        }
    }
}
