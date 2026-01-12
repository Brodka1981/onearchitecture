using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO
{
    public class CustomerInvoiceIdentity
    {
        public string InvoicePec { get; set; }
        public string SdiCode { get; set; }
        public InvoiceCustomerType? CustomerType { get; set; }
    }
}
