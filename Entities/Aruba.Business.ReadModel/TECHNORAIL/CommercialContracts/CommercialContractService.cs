using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractService
    {
        public int ServiceId { get; set; }
        public int ServiceArticleId { get; set; }
        public int? ServiceArticleCategoryId { get; set; }
        public int? ServiceArticleSubCategoryId { get; set; }
        public string ServiceArticleCategoryName { get; set; }
        public string ServiceArticleSubCategoryName { get; set; }
        public string Description { get; set; }
        public decimal? PriceOneTime { get; set; }
        public decimal? PriceMonthly { get; set; }
        public string Note { get; set; }
        public int? Quantity { get; set; }
        public bool HasPricesInItemsDetail { get; set; }
        public List<CommercialContractServiceMetadata> ServiceMetadataCollection { get; set; }
        public bool? IsMetadataReady { get; set; }
        public bool IsCustom { get; set; }
        public CommercialContractServiceType ServiceType { get; set; }
        public bool IsDeprovisioned { get; set; }
        public int? IdPosizioneSAP { get; set; }
        public List<CommercialContractServiceItem> Items { get; set; }
    }
}