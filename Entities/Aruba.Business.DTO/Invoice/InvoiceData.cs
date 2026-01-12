using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO
{
    public class InvoiceData
    {
        public string Login { get; set; }
        public int LoginType { get; set; }
        public int IDServiceGroup { get; set; }
        public int IDCompany { get; set; }
        public InvoiceCustomerType CustomerType { get; set; }
        public string Firstname { get; set; }
        public string Surname { get; set; }
        public string BusinessName { get; set; }
        public string VatCode { get; set; }
        public string FiscalCode { get; set; }
        public string Address { get; set; }
        public string HouseNumber { get; set; }
        public string PostalCode { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Province { get; set; }
        public string Phone { get; set; }
        public string Cell { get; set; }
        public string Fax { get; set; }
        public string Email { get; set; }
        public string InvoicePec { get; set; }
        public string SdiCode { get; set; }
    }
}
