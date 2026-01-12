using Aruba.Business.ReadModel.Enums;
using Aruba.Business.ReadModel.INVOICE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class InvoiceData
    {
        public int IDInvoiceData { get; set; }
        public string Login { get; set; }
        public int LoginType { get; set; }
        public int IDServiceGroup { get; set; }
        public int IDCompany { get; set; }
        public Enums.InvoiceCustomerType CustomerType { get; set; }
        public string Firstname { get; set; }
        public string Surname { get; set; }
        public string BusinessName { get; set; }
        public string VATCode { get; set; }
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
        public string InvoicePEC { get; set; }
        public string SDICode { get; set; }
        public DateTime? CreatedOnUtc { get; set; }
        public DateTime? UpdatedOnUtc { get; set; }
        public string AppName { get; set; }
        public string ClientIP { get; set; }
        public DateTime? DeletedOnUtc { get; set; }
        public string CityCode { get; set; }
        public string StateProvinceCode { get; set; }
        public string CountryCode { get; set; }
        public PhoneNumber PhoneNumber { get; set; }
        public PhoneNumber MobileNumber { get; set; }
        public PhoneNumber FaxNumber { get; set; }
        public InvoiceType InvoiceType { get; set; }
        public string SDIRejectedReason { get; set; }
        public int? ExternalReferenceID { get; set; }
        public string ExternalDocumentID { get; set; }
    }
}
