using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using Aruba;

namespace Aruba.Business.ReadModel
{
    public class CustomerInfoContactData
    {
        public int CustomerIdentityID { get; set; }
        public int InstanceNumber { get; set; }
        public string Email { get; set; }
        public string SecondaryEmail { get; set; }        
        public char? Gender { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string BusinessName { get; set; }
        public string StreetAddress { get; set; }
        public string StreetNumber { get; set; }
        public string ZipCode { get; set; }
        public string CityCode { get; set; }
        public string City { get; set; }
        public string CountryCode { get; set; }
        public string CommLanguage { get; set; }
        public PhoneNumber PhoneNumber { get; set; }
        public PhoneNumber MobilePhoneNumber { get; set; }
        public PhoneNumber FaxNumber { get; set; }

        private DateTime? _birthDate { get; set; }
        public DateTime? BirthDate 
        {
            get
            {
                return _birthDate.FixDateTime1800ToNull();
            }
            set
            {
                _birthDate = value;
            }
        }
        
        public string FiscalCode { get; set; }
        public string VatNumber1 { get; set; }
        public string VatNumber2 { get; set; }
        public string Province { get; set; }
        public string ProvinceCode { get; set; }
        public CustomerIdentityType IdentityType { get; set; }
        public int? SubjectLegalTypeID { get; set; }        
        public DateTime? IdentificationDocumentValidFromDate { get; set; }
        public string CertifiedEmail { get; set; }
        public string IdentificationDocumentCertificationAuthority { get; set; }
        public int? DocumentTypeID { get; set; }
        public string IdentificationDocumentNumber { get; set; }
        public string BirthProvinceCode { get; set; }
        public string BirthProvince { get; set; }
        public string BirthCity { get; set; }
        public string BirthCityCode { get; set; }
        public string BirthCountryCode { get; set; }
        

        public int? ClientCode { get; set; }
        public string ClientCodeArubaDomains { get; set; }
        //public int? AnagraphicCode { get; set; }
        public string AnagraphicCode { get; set; }
        public string PassPartoutCode { get; set; }
        public int? FlagReseller { get; set; }
        public int? Imported { get; set; }

        public List<CustomerInfoNote> Notes { get; set; }

        public string Skype { get; set; }
        public string Facebook { get; set; }
        public string Twitter { get; set; }

        public string InvoiceSDICode { get; set; }
        public string InvoicePEC { get; set; }
    }
}
