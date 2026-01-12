namespace Aruba.Business.DTO
{
    public class SelectedPaymentType
    {
        public string PaymentTypeCode { get; set; }
        public string PaymentTypeSubCode { get; set; }
        public bool UseAutoRenew { get; set; }
    }
}
