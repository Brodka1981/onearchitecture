namespace Aruba.Business.ReadModel
{
    public class CustomerInvoiceIdentity
    {
        public Enums.InvoiceCustomerType CustomerType { get; set; }
        public string InvoicePec { get; set; }
        public string SdiCode { get; set; }
        public string Firstname { get; set; }
        public string Surname { get; set; }
        public string BusinessName { get; set; }
    }
}
