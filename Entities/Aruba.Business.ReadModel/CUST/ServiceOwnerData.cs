using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class ServiceOwnerData
    {
        public int OwnerDataId { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string FiscalCode { get; set; }
        public string VatNumber { get; set; }
        public string DocumentNumber { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string ZipCode { get; set; }
        public string Province { get; set; }
        public string Country { get; set; }
        public string PhoneNumber { get; set; }
        public string FaxNumber { get; set; }
        public string Email { get; set; }
        public int CustomerId { get; set; }        
        public string Nationality { get; set; }
        public string MobilePhoneNumber { get; set; }
        public string VatNumberRif { get; set; }
        public string CompanyRif { get; set; }
        public string Gender { get; set; }
        public DateTime? BirthDate { get; set; }
        public string BirthCity { get; set; }
        public string BirthProvince { get; set; }
        public string BirthCountry { get; set; }
        public string BusinessName { get; set; }
        public DateTime LastUpdateDate { get; set; }
        public int ServiceTabId { get; set; }
        public string ServiceTabName { get; set; }
        public bool FlagValidatedDoc { get; set; }
        public DateTime? DateValidatedDoc { get; set; }
    }
}
