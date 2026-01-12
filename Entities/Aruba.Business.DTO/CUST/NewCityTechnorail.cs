using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class NewCityTechnorail
    {
        public string Name { get; set; }
        public int ProvinceId { get; set; }
        public int IDRegione { get; set; }
        public string IstatCode { get; set; }
        public string CodiceCatastale { get; set; }
        public string CAP { get; set; }
        public string Prefix { get; set; }
        public bool IsSuppressed { get; set; }
        public string Username { get; set; }

        public static NewCityTechnorail CreateFromNewCity(NewCity newCity, int provinceId)
        {
            return new NewCityTechnorail
            {
                Name = newCity.Name,
                CAP = newCity.CAP,
                CodiceCatastale = newCity.CodiceCatastale,
                IDRegione = newCity.IDRegione,
                IsSuppressed = newCity.IsSuppressed,
                IstatCode = newCity.IstatCode,
                Prefix = newCity.Prefix,
                ProvinceId = provinceId,
                Username = newCity.Username
            };
        }
    }
}
