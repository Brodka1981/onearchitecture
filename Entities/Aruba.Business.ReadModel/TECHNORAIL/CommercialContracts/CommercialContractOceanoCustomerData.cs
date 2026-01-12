using System;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractOceanoCustomerData
    {
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string Province { get; set; }
        public string City { get; set; }
        public string Address { get; set; }
        public string PostalCode { get; set; }
        public string Country { get; set; }
        public string PhoneNumber { get; set; }
        public string FaxNumber { get; set; }
        public string Email { get; set; }
        public string FiscalCode { get; set; }
        public string LanguageCode { get; set; }
        public string VatNumber { get; set; }
        public bool? FlagAzPr { get; set; }
        public int CustomerId { get; set; }
    }
}
