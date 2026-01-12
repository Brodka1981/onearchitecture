using System;

namespace Aruba.Business.ReadModel
{
    public class ConventionCompanyInvoiceData
    {
        public int ConventionCompanyInvoiceDataID { get; set; }
        public string BusinessName { get; set; }
        public string Address { get; set; }
        public string PostalCode { get; set; }
        public string City { get; set; }
        public string Province { get; set; }
        public string State { get; set; }
        public string Phone { get; set; }
        public string Fax { get; set; }
        public string Email { get; set; }
        public string EmailPec { get; set; }
        public string FiscalCode { get; set; }
        public string VATNumber { get; set; }
        public string SDICode { get; set; }
        public Nullable<int> FiscalTypeID { get; set; }
        public int ConventionCompanyID { get; set; }
    }
}
