using System;

namespace Aruba.Business.DTO
{
    public class SpidImportDemographicData
    {
        public int CustomerType { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string BusinessName { get; set; }
        public string FiscalCode { get; set; }
        public string VATNumber { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string PR { get; set; }
        public string ZIPCode { get; set; }
        public string CoutryCode { get; set; }
        public string CellPhoneNumber { get; set; }
        public string TelNumber { get; set; }
        public string Email { get; set; }
        public DateTime? BirthDay { get; set; }
    }
}
