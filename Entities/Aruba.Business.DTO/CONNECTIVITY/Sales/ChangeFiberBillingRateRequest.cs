namespace Aruba.Business.DTO
{
    public class ChangeFiberBillingRateRequest
    {
        public int ServiceId { get; set; }
        public bool IsSimulated { get; set; }
        public string BillingRateCode { get; set; }
        public string Operator { get; set; }
        public string Note { get; set; }
    }
}
