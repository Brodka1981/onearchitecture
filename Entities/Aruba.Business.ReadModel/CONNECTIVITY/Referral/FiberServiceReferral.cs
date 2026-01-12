using System;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceReferral
    {
        public int ReferralId { get; set; }
        public int ReferrerServiceId { get; set; }
        public string ReferrerReferralCode { get; set; }
        public int ReferredServiceId { get; set; }
        public int CampaignId { get; set; }
        public string PriceListCode { get; set; }
        public bool IsEffective { get; set; }
        public DateTime? EffectiveOnUtc { get; set; }
        public bool IsFinalized { get; set; }
        public DateTime? FinalizedOnUtc { get; set; }
        public decimal DiscountedAmount { get; set; }
    }
}