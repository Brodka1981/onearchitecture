namespace Aruba.Business.DTO
{
    public class ContractRenewPar
    {
        public string ContractCode { get; set; }
        public int RenewalMonths { get; set; }
        public bool? sendMailToCustomer { get; set; }
        public bool? sendMailToSellers { get; set; }
        public bool? sendMailToOperators { get; set; }
        public string uniqueContextCode { get; set; }
        public bool? IsAutoRenew { get; set; }
        public int? MinContractDuration { get; set; }
    }
}
