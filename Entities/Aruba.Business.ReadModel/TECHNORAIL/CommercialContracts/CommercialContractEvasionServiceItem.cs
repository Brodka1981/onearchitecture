using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractEvasionServiceItem
    {
        public int ServiceItemId { get; set; }
        public int? ArticleId { get; set; }
        public string Description { get; set; }
        public int ResultQuantity { get; set; }
        public string ResourceCode { get; set; }
        public DateTime? ResourceAssignDate { get; set; }
        public bool? ResourceIsCustomProduct { get; set; }
        public List<CommercialContractEvasionServiceItemAvailableResource> AvailableResources { get; set; }
        public bool IsAdded { get; set; }
        public bool IsUpgraded { get; set; }
        public bool IsDowngraded { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsEvaded { get; set; }
        public bool CanEvade { get; set; }
        public int QuantityChange { get; set; }
        public int PreviousQuantity { get; set; }
        public int EvadedQuantity { get; set; }
        public bool IsDiscountArticle { get; set; }
        public bool IsMasterServiceArticle { get; set; }
        public bool HasDetailPrice { get; set; }
        public DateTime? EvasionDate { get; set; }
        public DateTime? PreviousEvasionDate { get; set; }
        public int? IdPosizioneSAP { get; set; }
        public DateTime? ActivationDate { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public int? IdPosizioneSAPRif { get; set; }
    }
}