namespace Aruba.Business.DTO
{
    public class CloudRephraseOrdersRequest
    {
        public string VatNumber { get; set; }
        public string VatRateCode { get; set; }
        public string Operator { get; set; }
        public CustomerInvoiceIdentity CustomerInvoiceIdentity { get; set; }
    }
}