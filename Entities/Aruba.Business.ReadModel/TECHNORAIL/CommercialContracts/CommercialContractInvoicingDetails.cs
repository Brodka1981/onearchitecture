namespace Aruba.Business.ReadModel
{
    public class CommercialContractInvoicingDetails : CommercialContractInvoicing
    {
        public string AccountingCodeDescription { get; set; }
        public decimal CustomerVatRate { get; set; }
        public string ContractStamp { get; set; }
    }
}