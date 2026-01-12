namespace Aruba.Business.DTO
{
    public class CommercialContractAutomaticRenewal
    {
        public int? ContractId { get; set; }

        public bool? SendMailToCustomer { get; set; }

        public bool? SendMailToSellers { get; set; }

        public bool IsAutomaticRenewalEnabled { get; set; }
    }
}
