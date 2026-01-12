namespace Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice
{
    public class PassiveInvoiceGetInvoiceExecutionsParameters
    {
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public int InvoiceId { get; set; }
    }
}
