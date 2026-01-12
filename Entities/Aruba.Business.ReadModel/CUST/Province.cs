using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class Province
    {
        public int ProvinceID { get; set; }
        public int CountryID { get; set; }
        public string Code { get; set; }
        public string NameEnglish { get; set; }
        public int? RegionID { get; set; }
        public List<City> Cities { get; set; }
    }
}
