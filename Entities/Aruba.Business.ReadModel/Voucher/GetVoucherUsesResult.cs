using System.Collections.Generic;

namespace Aruba.Business.ReadModel.Voucher
{
    public class GetVoucherUsesResult
    {
        public int Count { get; set; }
        public List<VoucherUsesResult> Vouchers { get; set; }
    }

    public class VoucherUsesResult
    {
        public System.Guid UseID { get; set; }
        public int VoucherID { get; set; }
        public string VoucherCode { get; set; }
        public string CompanyCode { get; set; }
        public string Username { get; set; }
        public string OrderCode { get; set; }
        public System.DateTime UsedOnUtc { get; set; }
        public string SalesAreaCode { get; set; }
        public decimal DiscountAmount { get; set; }
    }

}
