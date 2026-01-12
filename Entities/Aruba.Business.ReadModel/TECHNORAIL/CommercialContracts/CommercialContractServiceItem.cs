using System;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractServiceItem
    {
        public int ServiceItemId { get; set; }
        public int? ArticleId { get; set; }
        public int? CategoryId { get; set; }
        public int? SubCategoryId { get; set; }
        public string Description { get; set; }
        public int? Quantity { get; set; }
        public string ProductCode { get; set; }
        public bool IsBaseConfig { get; set; }
        public bool IsBundle { get; set; }
        public bool IsMasterServiceArticle { get; set; }
        public bool IsDiscountArticle { get; set; }
        public decimal? PriceOneTime { get; set; }
        public decimal? PriceMonthly { get; set; }
        public decimal OriginalPrice { get; set; }
        public bool ArticleAccountingOneTime { get; set; }
        public bool ArticleAccountingRecurrent { get; set; }
        public string ResourceCode { get; set; }
        public int? IdPosizioneSAP { get; set; }
        public DateTime? ActivationDate { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public int? IdPosizioneSAPRif { get; set; }
    }
}