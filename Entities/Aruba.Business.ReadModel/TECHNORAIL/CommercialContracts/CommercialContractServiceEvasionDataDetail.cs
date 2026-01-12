using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractServiceEvasionDataDetail
    {
        public int ServiceId { get; set; }
        public int ServiceArticleId { get; set; }
        public int? ServiceCategoryId { get; set; }
        public int? ServiceSubcategoryId { get; set; }
        public CommercialContractServiceType ServiceType { get; set; }
        public string Description { get; set; }
        public bool IsAdded { get; set; }
        public bool IsUpgraded { get; set; }
        public bool IsDowngraded { get; set; }
        public bool IsDeleted { get; set; }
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
        public bool ServiceIsCustom { get; set; }
        public List<CommercialContractServiceItemEvasionDataDetail> Items { get; set; }       
        public int? PreviousServiceId { get; set; }
        public bool HasPricesInItemsDetail { get; set; }
        public int? CurrentServiceId { get; set; }
        public bool IsMetadataReady { get; set; }
        public bool IsPriceOnlyChange { get; set; }
        public DateTime? ActivationDate { get; set; }
        public int? IDPosizioneSAP { get; set; }
    }

    public class CommercialContractServiceItemEvasionDataDetail
    {
        public CommercialContractServiceItemEvasionData CurrentItem { get; set; }
        public CommercialContractServiceItemEvasionData LastItemEvaded { get; set; }

    }
}