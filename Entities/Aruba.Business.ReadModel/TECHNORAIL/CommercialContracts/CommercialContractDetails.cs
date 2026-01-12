namespace Aruba.Business.ReadModel
{
    public class CommercialContractDetails : CommercialContract
    {
        public decimal CustomerVatRate { get; set; }
        public CustomerResult MigratedCustomer { get; set; }
        public string ContractStamp { get; set; }
    }
}