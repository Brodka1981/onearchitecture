using System;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractServiceItemEvasionData
    {
        public int ServiceItemId { get; set; }
        public int? ArticleId { get; set; }
        public int? ArticleCategoryId { get; set; }
        public int? ArticleSubcategoryId { get; set; }
        public string Description { get; set; }
        public string ResourceCode { get; set; }
        public DateTime? ResourceAssignDate { get; set; }
        public bool? ResourceIsCustomProduct { get; set; }
        public bool IsMasterServiceArticle { get; set; }
        public bool IsDiscountArticle { get; set; }
        public bool IsAdded { get; set; }
        public bool IsUpgraded { get; set; }
        public bool IsDowngraded { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsEvaded { get; set; }
        public bool CanEvadeItem { get; set; }
        public int QuantityChange { get; set; }
        public int ResultQuantity { get; set; }
        public int PreviousQuantity { get; set; }
        public int EvadedQuantity { get; set; }
        public decimal? OneTimePriceChange { get; set; }
        public decimal? ResultOneTimePrice { get; set; }
        public decimal? PreviousOneTimePrice { get; set; }
        public decimal? MonthlyPriceChange { get; set; }
        public decimal? ResultMonthlyPrice { get; set; }
        public decimal? PreviousMonthlyPrice { get; set; }
        public int? CurrentServiceItemId { get; set; }
        public int? PreviousServiceItemId { get; set; }
        public bool IsPriceOnlyChange { get; set; }
        public bool IsChanged { get; set; }
        public DateTime? EvasionDate { get; set; }
        public DateTime? PreviousEvasionDate { get; set; }
        public int? IDPosizioneSAP { get; set; }
        public DateTime? ActivationDate { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public int? IdPosizioneSAPRif { get; set; }
    }
}