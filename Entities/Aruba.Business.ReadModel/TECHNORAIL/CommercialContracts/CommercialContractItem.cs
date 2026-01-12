using System;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractItem
    {
        public int ArticleId { get; set; }
        public string ArticleDescription { get; set; }
        public int Quantity { get; set; }
        public decimal? Price { get; set; }
        public int Duration { get; set; }
        public bool IsRenew { get; set; }
        public bool IsFlagEvaso { get; set; }
        public DateTime? EvasionDate { get; set; }
        public DateTime? CompetenceStartDate { get; set; }
        public DateTime? CompetenceEndDate { get; set; }
        public int? ServiceId { get; set; }
    }
}
