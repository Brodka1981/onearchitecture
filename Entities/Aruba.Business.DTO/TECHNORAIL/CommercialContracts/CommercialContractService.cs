using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class CommercialContractService
    {
        public int? ServiceId { get; set; }
        public int ServiceArticleId { get; set; }
        public string Description { get; set; }
        public decimal? PriceOneTime { get; set; }
        public decimal? PriceMonthly { get; set; }
        public string Note { get; set; }
        public int? Quantity { get; set; }
        public bool HasPricesInItemsDetail { get; set; }
        public List<CommercialContractServiceMetadataItem> ServiceMetadataCollection { get; set; }
        public bool? IsMetadataReady { get; set; }
        public int? IdPosizioneSAP { get; set; }
        public CommercialContractServiceType ServiceType { get; set; }
        public List<CommercialContractServiceItem> Items { get; set; }
    }
}