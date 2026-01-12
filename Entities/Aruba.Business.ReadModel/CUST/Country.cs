using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class Country
    {
        public int CountryID { get; set; }
        public string IsoCode { get; set; }
        public string PhonePrefix { get; set; }
        public string NameEnglish { get; set; }
        public List<Province> Provinces { get; set; }
        public List<City> Cities { get; set; }
        public string ITFCCode { get; set; }
        public bool IsEU { get; set; }
    }
}
