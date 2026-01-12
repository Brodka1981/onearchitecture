namespace Aruba.Business.DTO
{
    public class CreateFlexibleContractRequest
    {
        public string Login { get; set; }
        public string CompanyCode { get; set; }
        public string LanguageCode { get; set; }
        public int InvoiceFrequency { get; set; }
        public string Note { get; set; }
        public string OperatorName { get; set; }
        public int PaymentTypeID { get; set; }
        public decimal? Overdraft { get; set; }
        public string ContractCode { get; set; }
        public string OfferCode { get; set; }
        public int? MonthsContractDuration { get; set; }
        public bool? SysINTCallback { get; set; }
        public string xCorrelationId { get; set; }
        public string ContractVersion { get; set; }
        public bool HideContractInCustomerArea { get; set; }
    }    
}
