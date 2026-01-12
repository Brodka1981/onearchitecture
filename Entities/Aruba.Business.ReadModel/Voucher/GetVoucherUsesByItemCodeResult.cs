using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel.Voucher
{
    public class GetVoucherUsesByItemCodeResult
    {
        public int Count { get; set; }
        public List<VoucherUsesByItemResult> VoucherUseItems { get; set; }
    }

    public class VoucherUsesByItemResult
    {
        public int VoucherID { get; set; }
        public int VoucherVersion { get; set; }
        public string VoucherCode { get; set; }
        public int DiscountTypeID { get; set; }
        public decimal DiscountValue { get; set; }
        public string CompanyCode { get; set; }
        public string Username { get; set; }
        public string SalesAreaCode { get; set; }
        public string OrderCode { get; set; }
        public System.DateTime UsedOnUtc { get; set; }
        public string UseID { get; set; }
        public string ArticleCode { get; set; }
        public string ProductFamilyCode { get; set; }
        public string PurchaseTypeCode { get; set; }
        public bool IsPromotionalArticle { get; set; }
        public decimal Amount { get; set; }
        public decimal IVA { get; set; }
        public Nullable<decimal> DiscountAmount { get; set; }
        public bool Applied { get; set; }
        public string OrderItemCode { get; set; }
    }
}
