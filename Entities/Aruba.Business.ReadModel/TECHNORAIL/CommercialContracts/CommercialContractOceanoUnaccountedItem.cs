using System;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractOceanoUnaccountedItem
    {
        public int ItemId { get; set; }
        public int ArticleId { get; set; }
        public string ArticleDescription { get; set; }
        public int Quantity { get; set; }
        public decimal Cost { get; set; }
        public DateTime EvasionDate { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsOneTimeCost { get; set; }
        public bool IsDiscountArticle { get; set; }
        public bool IsBillingPostponed { get; set; }
    }
}