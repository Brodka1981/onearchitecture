namespace Aruba.Business.ReadModel
{
    public class FiberServiceDiscountVoucherCampaign
    {
        public int CampaignId { get; set; }
        public string CampaignCode { get; set; }
        public string CampaignDescription { get; set; }
        public string DiscountContext { get; set; }
        public string VoucherCodePrefix { get; set; }
        public bool IsGeneric { get; set; }
        public bool IsReferral { get; set; }
    }
}