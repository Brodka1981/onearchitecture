namespace Aruba.Business.ReadModel.CONNECTIVITY.PassiveInvoice
{
    public class PassiveInvoiceValidateInvoiceFileResponse
    {
        public int TotalLines { get; set; }
        public bool IsValid { get; set; }
        public string ErrorDescription { get; set; }
    }
}
