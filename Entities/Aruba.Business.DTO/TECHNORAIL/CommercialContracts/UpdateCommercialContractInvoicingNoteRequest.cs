namespace Aruba.Business.DTO
{
    public class UpdateCommercialContractInvoicingNoteRequest
    {
        public int ContractId { get; set; }
        public string BillingNote { get; set; }
        public string ContractStamp { get; set; }
    }
}