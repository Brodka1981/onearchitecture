using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractEvasionService
    {
        public int ServiceId { get; set; }
        public int ServiceArticleId { get; set; }
        public int? ServiceCategoryId { get; set; }
        public int? ServiceSubcategoryId { get; set; }
        public CommercialContractServiceType ServiceType { get; set; }
        public bool ServiceIsCustom { get; set; }
        public string Description { get; set; }
        public int ResultQuantity { get; set; }
        public List<CommercialContractEvasionAssignedService> AssignedServices { get; set; }
        public List<int> AssignedOrders { get; set; }
        public List<CommercialContractEvasionServiceItem> Items { get; set; }
        public bool IsAdded { get; set; }
        public bool IsUpgraded { get; set; }
        public bool IsDowngraded { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsEvaded { get; set; }
        public bool CanEvade { get; set; }
        public int QuantityChange { get; set; }
        public int PreviousQuantity { get; set; }
        public int EvadedQuantity { get; set; }
        public int? PreviousServiceId { get; set; }
        public List<CommercialContractServiceMetadata> ServiceMetadataCollection { get; set; }
        public bool HasPricesInItemsDetail { get; set; }
        public bool IsMetadataReady { get; set; }
        public DateTime? ActivationDate { get; set; }
        public int? IdPosizioneSAP { get; set; }
    }
}