using System.Collections.Generic;

namespace Aruba.Business.ReadModel.Voucher
{

    public class GetVoucherUseItemsResult
    {
        public int Count { get; set; }
        public List<VoucherUseItemsResult> VoucherUseItems { get; set; }
    }

    public class VoucherUseItemsResult
    {
        public System.Guid ID { get; set; }
        public string UseID { get; set; }
        public string Code { get; set; }
        public string ArticleCode { get; set; }
        public string ProductFamilyCode { get; set; }
        public string PurchaseTypeCode { get; set; }
        public bool IsPromotionalArticle { get; set; }
        public decimal Amount { get; set; }
        public decimal IVA { get; set; }
        public decimal? DiscountAmount { get; set; }
        public bool Applied { get; set; }
    }
}
