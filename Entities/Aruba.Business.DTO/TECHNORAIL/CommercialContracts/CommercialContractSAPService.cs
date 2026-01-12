using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CommercialContractSAPService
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
        public List<CommercialContractSAPServiceItem> Items { get; set; }
    }
    public class CommercialContractSAPServiceItem
    {
        public int? OriginalServiceItemID { get; set; }
        public int? ServiceItemId { get; set; }
        public int? ArticleId { get; set; }
        public string Description { get; set; }
        public int? Quantity { get; set; }
        public string ProductCode { get; set; }
        public bool IsBaseConfig { get; set; }
        public bool IsBundle { get; set; }
        public bool IsMasterServiceArticle { get; set; }
        public bool IsDiscountArticle { get; set; }
        public decimal? PriceOneTime { get; set; }
        public decimal? PriceMonthly { get; set; }
        public int? IdPosizioneSAP { get; set; }
        public DateTime? ActivationDate { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public int? IdPosizioneSAPRif { get; set; }
    }
}
