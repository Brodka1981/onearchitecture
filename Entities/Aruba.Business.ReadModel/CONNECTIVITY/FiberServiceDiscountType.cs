namespace Aruba.Business.ReadModel
{
    public class FiberServiceDiscountType
    {
        public string DiscountCode { get; set; }
        public string PromoName { get; set; }
        public bool IsPromo { get; set; }
        public bool IsVoucher { get; set; }
        public int? ApplyDuration { get; set; }
        public decimal? MaxOneTimeAmount { get; set; }
        public bool IsCustomApply { get; set; }
        public bool IsBundle { get; set; }
        public bool IsReferralCampaign { get; set; }
        public int? CampaignId { get; set; }
    }
}