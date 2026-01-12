using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel.Voucher
{
    public class GetVoucherWithPagingResult
    {
        public string VoucherKey { get; set; }
        public string Description { get; set; }
        public string Url { get; set; }
        public int VoucherType { get; set; }
        public int Currency { get; set; }
        public decimal? Price { get; set; }
        public int DiscountTypeID { get; set; }
        public DateTime SentDate { get; set; }
        public int DutyDuration { get; set; }
        public int VoucherStatusID { get; set; }
        public DateTime? ExpirationDate { get; set; }
    }

    public class GetVouchersWithPagingResult
    {
        public int VouchersCount { get; set; }
        public List<GetVoucherWithPagingResult> Vouchers { get; set; }
    }

}
