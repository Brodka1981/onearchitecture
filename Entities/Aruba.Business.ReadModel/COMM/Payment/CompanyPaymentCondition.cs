namespace Aruba.Business.ReadModel
{
    public class CompanyPaymentCondition
    {
        public int CompanyPaymentConditionID { get; set; }
        public string CompanyCode { get; set; }

        public string CompanyPaymentConditionCode { get; set; }
        public string Description { get; set; }
        public bool IsDefault { get; set; }
        public bool IsDelayedPayment { get; set; }

        public int? RelativeIndex { get; set; }
    }
}
