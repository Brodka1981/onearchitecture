using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel.Voucher
{
    public class GetVoucherResult
    {
        public int ID { get; set; }
        public int Version { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public string ExternalCode { get; set; }
        public Nullable<int> VoucherCampaignID { get; set; }
        public bool AllowOnlyValidRangeRules { get; set; }
        public bool AllowOnlyCompanyRules { get; set; }
        public bool AllowOnlyLoginRules { get; set; }
        public bool AllowOnlySalesAreaRules { get; set; }
        public bool AllowOnlyProductFamilyRules { get; set; }
        public bool AllowOnlyArticleRules { get; set; }
        public bool AllowOnlyPurchaseTypeRules { get; set; }
        public bool AllowOnlyMetadataRules { get; set; }
        public bool AllowPromotionalArticles { get; set; }
        public bool ApplyOnlyOnFirstDiscountable { get; set; }
        public string DiscountArticleCode { get; set; }
        public int DiscountTypeID { get; set; }
        public decimal DiscountValue { get; set; }
        public int? MaxDiscountTypeID { get; set; }
        public decimal? MaxDiscountValue { get; set; }
        public int? MaxDiscountThresholdActionID { get; set; }
        public int? MinDiscountedTypeID { get; set; }
        public decimal? MinDiscountedValue { get; set; }
        public int? MinDiscountedThresholdActionID { get; set; }
        public Nullable<int> SameLoginMaxNumberOfUses { get; set; }
        public Nullable<int> MaxNumberOfUses { get; set; }
        public int CurrentNumberOfUses { get; set; }
        public bool Deleted { get; set; }
        public System.DateTime CreatedOnUtc { get; set; }
        public string CreatedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOnUtc { get; set; }
        public string ModifiedBy { get; set; }
        public Nullable<System.DateTime> DeletedOnUtc { get; set; }
        public string DeletedBy { get; set; }
        

        public List<SaleAreaRule> SalesAreaRules { get; set; }
        public List<ProductFamilyRule> ProductFamilyRules { get; set; }
        public List<ArticleRule> ArticleRules { get; set; }
        public List<PurchaseTypeRule> PurchaseTypeRules { get; set; }
        public List<ValidityRangeRule> ValidityRangeRules { get; set; }
        public List<MetadataRules> MetadataRules { get; set; }
        public List<ArticleNotAllowed> ArticlesNotAllowed { get; set; }
        public int? MinFilterType { get; set; }
        public decimal? MinFilterValue { get; set; }
        public int? MaxFilterType { get; set; }
        public decimal? MaxFilterValue { get; set; }

    }

    public class SaleAreaRule
    {
        public string CompanyCode { get; set; }
        public string SalesAreaCode { get; set; }
        public bool Allow { get; set; }
    }

    public class ProductFamilyRule 
    {
        public string CompanyCode { get; set; }
        public string ProductFamilyCode { get; set; }
        public bool Allow { get; set; }
    }

    public class ArticleRule
    {
        public string CompanyCode { get; set; }
        public string ArticleCode { get; set; }
        public bool Allow { get; set; }
    }

    public class ArticleNotAllowed
    {
        public string CompanyCode { get; set; }
        public string ArticleCode { get; set; }
        public bool Allow { get; set; }
    }

    public class PurchaseTypeRule
    {
        public string PurchaseTypeCode { get; set; }
        public bool Allow { get; set; }
    }

    public class MetadataRules
    {
        public string CompanyCode { get; set; }
        public string MetadataCode { get; set; }
        public bool Allow { get; set; }
    }

    public class ValidityRangeRule 
    {
        public System.DateTime? ValidityBeginUtc { get; set; }
        public System.DateTime? ValidityEndUtc { get; set; }
        public bool Allow { get; set; }
    }
}
