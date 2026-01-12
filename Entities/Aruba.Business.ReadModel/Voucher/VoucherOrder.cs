using System.Collections.Generic;

namespace Aruba.Business.ReadModel.Voucher
{
    public class VoucherOrder
    {
        public string Code { get; set; }

        public string CompanyCode { get; set; }
        public string Username { get; set; }
        public string SalesAreaCode { get; set; }

        public virtual List<OrderItem> Items { get; set; }

        public string VoucherCode { get; set; }

        public class OrderItem
        {
            public string Code { get; set; }
            public string ProductFamilyCode { get; set; }
            public string ArticleCode { get; set; }
            public string ProductCode { get; set; }
            public string PurchaseTypeCode { get; set; }
            public bool IsPromotionalArticle { get; set; }
            public decimal Amount { get; set; }
            public decimal VAT { get; set; }
            public virtual List<VoucherMetadataItem> MetadataItems { get; set; }
            public int? Duration { get; set; }

            public class VoucherMetadataItem
            {
                public string Item { get; set; }
            }
        }

    }
}
