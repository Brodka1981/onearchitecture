using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractVisionService
    {
        public CommercialContractServiceType ServiceType { get; set; }
        public int? ServiceCategoryId { get; set; }
        public int? ServiceSubcategoryId { get; set; }
        public int ServiceArticleId { get; set; }
        public string Description { get; set; }
        public bool IsAdded { get; set; }
        public bool IsUpgraded { get; set; }
        public bool IsDowngraded { get; set; }
        public bool IsDeleted { get; set; }
        public int QuantityChange { get; set; }
        public int ResultQuantity { get; set; }
        public int PreviousQuantity { get; set; }
        public decimal? OneTimePriceChange { get; set; }
        public decimal? ResultOneTimePrice { get; set; }
        public decimal? PreviousOneTimePrice { get; set; }
        public decimal? MonthlyPriceChange { get; set; }
        public decimal? ResultMonthlyPrice { get; set; }
        public decimal? PreviousMonthlyPrice { get; set; }
        public int? IdPosizioneSAP { get; set; }
        public List<CommercialContractVisionServiceItem> Items { get; set; }
        public List<CommercialContractServiceMetadata> ServiceMetadataCollection { get; set; }

    }
}