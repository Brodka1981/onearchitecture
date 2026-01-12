using Aruba.Business.DTO.Enums;
using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class SetCustomerAreaInvoiceData
    {
        public int InvoiceId { get; set; }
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
        public string CountryCode { get; set; }
        public string ProvinceCode { get; set; }
        public string Phone { get; set; }
        public string Mobile { get; set; }
        public string Fax { get; set; }
        public string Email { get; set; }
        public InvoiceType InvoiceType { get; set; }
        public string InvoiceTypeValue { get; set; }
    }
}
