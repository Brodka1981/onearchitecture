using System;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractEvasionOrderItem
    {
        public int ContractItemId { get; set; }
        public int ItemId { get; set; }
        public int ArticleId { get; set; }
        public int Duration { get; set; }
        public int? BundleId { get; set; }
        public bool IsEvaded { get; set; }
        public int OrderId { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal? AdjustedPrice { get; set; }
        public int? AdjustedDuration { get; set; }
        public bool IsAdjusted { get; set; }
        public bool IsFree { get; set; }
        public Enums.CommContractsRequestSavingType RequestSavingType { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsBillingPostponed { get; set; }
    }
}