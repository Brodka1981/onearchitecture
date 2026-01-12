using Aruba.Business.DTO.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class ConnectivityOwnerData
    {
        public int? SubjectType { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string BusinessName { get; set; }
        public string FiscalCode { get; set; }
        public string VatNumber { get; set; }
        public string CountryCode { get; set; }
        public string ProvinceCode { get; set; }
        public string PostalCode { get; set; }
        public string City { get; set; }
        public string CityCode { get; set; }
        public string Address { get; set; }
        public string AddressNumber { get; set; }
        public PhoneNumber PhoneNumber { get; set; }
        public PhoneNumber MobilePhoneNumber { get; set; }
        public string Email { get; set; }
    }
}