using System;

namespace Aruba.Business.ReadModel.Voucher
{
    public class VoucherUseResult
    {
        public Guid ID { get; set; }
        public int VoucherID { get; set; }
        public string CompanyCode { get; set; }
        public string Username { get; set; }
        public string SalesAreaCode { get; set; }
        public string OrderCode { get; set; }
        public decimal DiscountAmount { get; set; }
        public DateTime UsedOnUtc { get; set; }
        public int VoucherVersion { get; set; }
    }
}
