using System.Collections.Generic;

namespace Aruba.Business.DTO.Voucher
{
    public class VoucherGeneration : VoucherGenerationBase
    {
        public string Code { get; set; }
        public string ExternalCode { get; set; }
    }

    public class VoucherGenerationBase
    {
        public string Description { get; set; }
        public int? VoucherCampaignID { get; set; }

        public bool AllowOnlyValidityRangeRules { get; set; }
        public bool AllowOnlyCompanyRules { get; set; }
        public bool AllowOnlyProductFamilyRules { get; set; }
        public bool AllowOnlySalesAreaRules { get; set; }
        public bool AllowPromotionalArticles { get; set; }
        public bool AllowOnlyArticleRules { get; set; }
        public bool AllowOnlyPurchaseTypeRules { get; set; }
        public bool AllowOnlyMetadataRules { get; set; }
        public bool ApplyOnlyOnFirstDiscountable { get; set; }
        public List<VoucherValidityRangeRule> ValidityRangeRules { get; set; }
        public List<VoucherCompanyRule> CompanyRules { get; set; }
        public List<VoucherProductFamilyRule> ProductFamilyRules { get; set; }
        public List<VoucherSalesAreaRule> SalesAreaRules { get; set; }
        public List<VoucherArticleRule> ArticleRules { get; set; }
        public List<VoucherPurchaseTypeRule> PurchaseTypeRules { get; set; }
        public List<VoucherMetadataRule> MetadataRules { get; set; }
        public List<VoucherArticleNotAllowed> ArticlesNotAllowed { get; set; }

        public string DiscountArticleCode { get; set; }
        public decimal DiscountValue { get; set; }
        public int DiscountTypeID { get; set; }
        public decimal MinDiscountValue { get; set; }
        public int MinDiscountTypeID { get; set; }
        public int MinDiscountThresholdActionID { get; set; }
        public decimal MaxDiscountValue { get; set; }
        public int MaxDiscountTypeID { get; set; }
        public int MaxDiscountThresholdActionID { get; set; }
        public int? MaxNumberOfUses { get; set; }
        public int? SameLoginMaxNumberOfUses { get; set; }

        public string Operator { get; set; }

        public int? MinFilterType { get; set; }
        public decimal? MinFilterValue { get; set; }
        public int? MaxFilterType { get; set; }
        public decimal? MaxFilterValue { get; set; }
    }
}