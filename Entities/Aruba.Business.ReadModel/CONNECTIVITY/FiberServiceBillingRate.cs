namespace Aruba.Business.ReadModel
{
    public class FiberServiceBillingRate
    {
        public int RateId { get; set; }
        public string Code { get; set; }
        public decimal OrderVatRate { get; set; }
        public string OrderVatRateCode { get; set; }
        public string DiscountContext { get; set; }
        public bool IsStandard { get; set; }
    }
}
