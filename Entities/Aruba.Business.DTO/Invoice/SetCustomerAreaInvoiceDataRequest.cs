
using Aruba.Business.DTO.Enums;
using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class SetCustomerAreaInvoiceDataRequest : SetCustomerAreaInvoiceData
    {
        public int IDCompany { get; set; }
        public string Login { get; set; }
        public string Operator { get; set; }
        public string ClientIP { get; set; }
        public string AppName { get; set; }

        public SetCustomerAreaInvoiceDataRequest()
        {                
        }

        public SetCustomerAreaInvoiceDataRequest(SetCustomerAreaInvoiceData baseData)
        {
            this.CustomerType = baseData.CustomerType;
            this.Address = baseData.Address;
            this.BusinessName = baseData.BusinessName;
            this.City = baseData.City;
            this.CountryCode = baseData.CountryCode;
            this.Email = baseData.Email;
            this.Firstname = baseData.Firstname;
            this.FiscalCode = baseData.FiscalCode;
            this.HouseNumber = baseData.HouseNumber;
            this.InvoiceId = baseData.InvoiceId;
            this.InvoiceType = baseData.InvoiceType;
            this.InvoiceTypeValue = baseData.InvoiceTypeValue;
            this.Phone = baseData.Phone;
            this.Mobile = baseData.Mobile;
            this.Fax = baseData.Fax;
            this.PostalCode = baseData.PostalCode;
            this.ProvinceCode = baseData.ProvinceCode;
            this.Surname = baseData.Surname;
            this.VatCode = baseData.VatCode;
        }
    }
}