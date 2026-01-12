using System;
using System.Collections.Generic;


namespace Aruba.Business.DTO.Voucher
{
    public class Campaign
    {
        public int ID { get; set; }
        public string Description { get; set; }
    }

    public class Voucher
    {
        public int ID { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public string ExternalCode { get; set; }
        public int? VoucherCampaignID { get; set; }

        public bool AllowOnlyValidityRangeRules { get; set; }
        public bool AllowOnlyCompanyRules { get; set; }
        public bool AllowOnlyLoginRules { get; set; }
        public bool AllowOnlySalesAreaRules { get; set; }
        public bool AllowOnlyProductFamilyRules { get; set; }
        public bool AllowOnlyArticleRules { get; set; }
        public bool AllowOnlyPurchaseTypeRules { get; set; }
        public bool AllowOnlyMetadataRules { get; set; }
        public bool AllowPromotionalArticles { get; set; }
        public bool ApplyOnlyOnFirstDiscountable { get; set; }

        public List<VoucherValidityRangeRule> ValidityRangeRules { get; set; }
        public List<VoucherCompanyRule> CompanyRules { get; set; }
        public List<VoucherLoginRule> LoginRules { get; set; }
        public List<VoucherSalesAreaRule> SalesAreaRules { get; set; }
        public List<VoucherProductFamilyRule> ProductFamilyRules { get; set; }
        public List<VoucherArticleRule> ArticleRules { get; set; }
        public List<VoucherPurchaseTypeRule> PurchaseTypeRules { get; set; }
        public List<VoucherMetadataRule> MetadataRules { get; set; }
        public List<VoucherArticleNotAllowed> ArticlesNotAllowedRules { get; set; }

        public string DiscountArticleCode { get; set; }

        public int DiscountTypeID { get; set; }
        public decimal DiscountValue { get; set; }
        public int? MaxDiscountTypeID { get; set; }
        public decimal? MaxDiscountValue { get; set; }
        public int? MaxDiscountThresholdActionID { get; set; }
        public int? MinDiscountedTypeID { get; set; }
        public decimal? MinDiscountedValue { get; set; }
        public int? MinDiscountedThresholdActionID { get; set; }
        public int? MaxNumberOfUses { get; set; }

        public int? SameLoginMaxNumberOfUses { get; set; }
        public string Operator { get; set; }

        public int? MinFilterType { get; set; }
        public decimal? MinFilterValue { get; set; }
        public int? MaxFilterType { get; set; }
        public decimal? MaxFilterValue { get; set; }

    }


    public class VoucherValidityRangeRule : IEquatable<VoucherValidityRangeRule>
    {
        //public int ID { get; set; }
        public DateTime ValidityBeginUtc { get; set; }
        public DateTime ValidityEndUtc { get; set; }
        public bool Allow { get; set; }


        public bool Equals(VoucherValidityRangeRule other)
        {
            if (Object.ReferenceEquals(other, null)) return false;
            if (Object.ReferenceEquals(this, other)) return true;

            return this.Allow == other.Allow && this.ValidityBeginUtc == other.ValidityBeginUtc && this.ValidityEndUtc == other.ValidityEndUtc;
        }

        public override int GetHashCode()
        {
            return ValidityBeginUtc.GetHashCode() ^ ValidityEndUtc.GetHashCode() ^ Allow.GetHashCode();
        }
    }


    public class VoucherMetadataRule : IEquatable<VoucherMetadataRule>
    {
        public string MetadataCode { get; set; }
        public string CompanyCode { get; set; }
        public bool Allow { get; set; }

        public bool Equals(VoucherMetadataRule other)
        {
            if (Object.ReferenceEquals(other, null)) return false;
            if (Object.ReferenceEquals(this, other)) return true;

            return this.Allow == other.Allow && this.MetadataCode == other.MetadataCode;
        }

        public override int GetHashCode()
        {
            return MetadataCode.GetHashCode() ^ CompanyCode.GetHashCode() ^ Allow.GetHashCode();
        }

    }

    public class VoucherArticleNotAllowed : IEquatable<VoucherArticleNotAllowed>
    {
        public string ArticleCode { get; set; }
        public string CompanyCode { get; set; }
        public bool Allow { get; set; }

        public bool Equals(VoucherArticleNotAllowed other)
        {
            if (Object.ReferenceEquals(other, null)) return false;
            if (Object.ReferenceEquals(this, other)) return true;

            return this.Allow == other.Allow && this.ArticleCode == other.ArticleCode;
        }

        public override int GetHashCode()
        {
            return ArticleCode.GetHashCode() ^ CompanyCode.GetHashCode() ^ Allow.GetHashCode();
        }

    }


    public class VoucherPurchaseTypeRule : IEquatable<VoucherPurchaseTypeRule>
    {
        //public int ID { get; set; }        
        public string PurchaseTypeCode { get; set; }
        public bool Allow { get; set; }

        public bool Equals(VoucherPurchaseTypeRule other)
        {
            if (Object.ReferenceEquals(other, null)) return false;
            if (Object.ReferenceEquals(this, other)) return true;

            return this.Allow == other.Allow && this.PurchaseTypeCode == other.PurchaseTypeCode;
        }

        public override int GetHashCode()
        {
            return PurchaseTypeCode.GetHashCode() ^ Allow.GetHashCode();
        }
    }

    public class VoucherPromotionRule : IEquatable<VoucherPromotionRule>
    {
        //public int ID { get; set; }        
        public string PromotionCode { get; set; }
        public string CompanyCode { get; set; }
        public bool Allow { get; set; }

        public bool Equals(VoucherPromotionRule other)
        {
            if (Object.ReferenceEquals(other, null)) return false;
            if (Object.ReferenceEquals(this, other)) return true;

            return this.Allow == other.Allow && this.PromotionCode == other.PromotionCode && this.CompanyCode == other.CompanyCode;
        }

        public override int GetHashCode()
        {
            return PromotionCode.GetHashCode() ^ CompanyCode.GetHashCode() ^ Allow.GetHashCode();
        }
    }


    public class VoucherProductFamilyRule : IEquatable<VoucherProductFamilyRule>
    {
        //public int ID { get; set; }
        public string ProductFamilyCode { get; set; }
        public string CompanyCode { get; set; }
        public bool Allow { get; set; }

        public bool Equals(VoucherProductFamilyRule other)
        {
            if (Object.ReferenceEquals(other, null)) return false;
            if (Object.ReferenceEquals(this, other)) return true;

            return this.Allow == other.Allow && this.ProductFamilyCode == other.ProductFamilyCode && this.CompanyCode == other.CompanyCode;
        }

        public override int GetHashCode()
        {
            return ProductFamilyCode.GetHashCode() ^ CompanyCode.GetHashCode() ^ Allow.GetHashCode();
        }
    }


    public class VoucherArticleRule : IEquatable<VoucherArticleRule>
    {
        //public int ID { get; set; }
        public string ArticleCode { get; set; }
        public string CompanyCode { get; set; }
        public bool Allow { get; set; }

        public bool Equals(VoucherArticleRule other)
        {
            if (Object.ReferenceEquals(other, null)) return false;
            if (Object.ReferenceEquals(this, other)) return true;

            return this.Allow == other.Allow && this.ArticleCode == other.ArticleCode && this.CompanyCode == other.CompanyCode;
        }

        public override int GetHashCode()
        {
            return ArticleCode.GetHashCode() ^ CompanyCode.GetHashCode() ^ Allow.GetHashCode();
        }
    }


    public class VoucherSalesAreaRule : IEquatable<VoucherSalesAreaRule>
    {
        //public int ID { get; set; }
        public string SalesAreaCode { get; set; }
        public string CompanyCode { get; set; }
        public bool Allow { get; set; }

        public bool Equals(VoucherSalesAreaRule other)
        {
            if (Object.ReferenceEquals(other, null)) return false;
            if (Object.ReferenceEquals(this, other)) return true;

            return this.Allow == other.Allow && this.SalesAreaCode == other.SalesAreaCode && this.CompanyCode == other.CompanyCode;
        }

        public override int GetHashCode()
        {
            return SalesAreaCode.GetHashCode() ^ CompanyCode.GetHashCode() ^ Allow.GetHashCode();
        }
    }


    public class VoucherLoginRule : IEquatable<VoucherLoginRule>
    {
        //public int ID { get; set; }
        public string Username { get; set; }
        public string CompanyCode { get; set; }
        public bool Allow { get; set; }

        public bool Equals(VoucherLoginRule other)
        {
            if (Object.ReferenceEquals(other, null)) return false;
            if (Object.ReferenceEquals(this, other)) return true;

            return this.Allow == other.Allow && this.Username == other.Username && this.CompanyCode == other.CompanyCode;
        }

        public override int GetHashCode()
        {
            return Username.GetHashCode() ^ CompanyCode.GetHashCode() ^ Allow.GetHashCode();
        }
    }


    public class VoucherCompanyRule : IEquatable<VoucherCompanyRule>
    {
        //public int ID { get; set; }
        public string CompanyCode { get; set; }
        public bool Allow { get; set; }

        public bool Equals(VoucherCompanyRule other)
        {
            if (Object.ReferenceEquals(other, null)) return false;
            if (Object.ReferenceEquals(this, other)) return true;

            return this.Allow.Equals(other.Allow) && this.CompanyCode.Equals(other.CompanyCode);
        }

        public override int GetHashCode()
        {
            int hashCompanyCode = CompanyCode == null ? 0 : CompanyCode.GetHashCode();
            int hashAllow = Allow.GetHashCode();

            return hashCompanyCode ^ hashAllow;
        }
    }
}
