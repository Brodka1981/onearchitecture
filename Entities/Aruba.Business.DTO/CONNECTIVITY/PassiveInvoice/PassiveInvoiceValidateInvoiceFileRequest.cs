namespace Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice
{
    public class PassiveInvoiceValidateInvoiceFileRequest
    {
        public int TemplateTypeId { get; set; }
        public string FileNamePdf { get; set; }
        public byte[] FileContent { get; set; }
    }
}
