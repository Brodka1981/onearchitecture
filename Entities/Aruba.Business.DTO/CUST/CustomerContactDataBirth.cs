using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CustomerContactDataBirth
    {
        public string CustomerCode { get; set; }
        public string BirthCity { get; set; }
        public string BirthCityCode { get; set; }        
        public string BirthProvince { get; set; }
        public string BirthCountryCode { get; set; }
        public string BirthCountry { get; set; }
        public DateTime BirthDate { get; set; }
    }
}
