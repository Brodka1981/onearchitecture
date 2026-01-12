using Aruba.Business.ReadModel.Enums;
using BusinessReadModel = Aruba.Business.ReadModel;

namespace Aruba.Business.ReadModel.INVOICE
{
    public class RejectedInvoiceData
    {
        public int IDInvoiceData { get; set; }
        public string Login { get; set; }
        public int LoginType { get; set; }
        public int IDCompany { get; set; }
        public InvoiceCustomerType CustomerType { get; set; }
        public string Firstname { get; set; }
        public string Surname { get; set; }
        public string BusinessName { get; set; }
        public string VatCode { get; set; }
        public string FiscalCode { get; set; }
        public string StreetAddress { get; set; }
        public string HouseNumber { get; set; }
        public string PostalCode { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string Province { get; set; }
        public string Email { get; set; }
        public string CityCode { get; set; }
        public string ProvinceCode { get; set; }
        public string CountryCode { get; set; }
        public BusinessReadModel.PhoneNumber Phone { get; set; }
        public BusinessReadModel.PhoneNumber Mobile { get; set; }
        public BusinessReadModel.PhoneNumber Fax { get; set; }
        public InvoiceType InvoiceType { get; set; }
        public string InvoiceTypeValue { get; set; }
    }
}