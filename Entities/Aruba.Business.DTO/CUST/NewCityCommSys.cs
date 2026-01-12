using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class NewCityCommSys
    {
        public string NameEnglish { get; set; }
        public int ProvinceId { get; set; }
        public int CountryId { get; set; }
        public string CodiceCatastale { get; set; }
        public bool IsSuppressed { get; set; }

        public static NewCityCommSys CreateFromNewCity(NewCity newCity, int provinceId)
        {
            return new NewCityCommSys
            {
                CodiceCatastale = newCity.CodiceCatastale,
                CountryId = 260,
                NameEnglish = newCity.Name,
                ProvinceId = provinceId,
                IsSuppressed = newCity.IsSuppressed
            };
        }
    }
}
