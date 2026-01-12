using System;

namespace Aruba.Business.DTO
{
    public class ModifiedCustomerContactData
    {
        public string Email { get; set; }
        public string SecondaryEmail { get; set; }
        public char? Gender { get; set; }
        public int? LegalTypeID { get; set; }
        public string StreetAddress { get; set; }
        public string StreetNumber { get; set; }
        public string ZipCode { get; set; }
        public string CityCode { get; set; }
        public string City { get; set; }
        //public string CoutryCode { get; set; }
        public PhoneNumber PhoneNumber { get; set; }
        public PhoneNumber MobilePhoneNumber { get; set; }
        public PhoneNumber FaxNumber { get; set; }
        //public DateTime BirthDate { get; set; }
        public string Province { get; set; }
        public string ProvinceCode { get; set; }

        public string CountryCode { get; set; }

        public DateTime? IdentificationDocumentValidToDate { get; set; }
        public DateTime? IdentificationDocumentValidFromDate { get; set; }
        public string CertifiedEmail { get; set; }
        public string IdentificationDocumentCertificationAuthority { get; set; }
        public int DocumentTypeID { get; set; }
        public string IdentificationDocumentNumber { get; set; }
        //public string BirthCity { get; set; }
        //public string BirthCityCode { get; set; }
        //public string BirthProvince { get; set; }
        //public string BirthProvinceCode { get; set; }
        //public string BirthCountryCode { get; set; }

        public string Skype { get; set; }
        public string Facebook { get; set; }
        public string Twitter { get; set; }
        public string FiscalCode { get; set; }
        public string VatNumber { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string BusinessName { get; set; }
    }
}
