using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class ModifiedCityTechnorail
    {
        public int IDComuni { get; set; }
        public int IDProvince { get; set; }
        public int IDRegione { get; set; }
        public string IstatCode { get; set; }
        public string CodiceCatastaleOld { get; set; }
        public string CodiceCatastaleNew { get; set; }
        public string CAP { get; set; }
        public string Prefix { get; set; }
        public bool IsSuppressed { get; set; }
        public string Username { get; set; }
    }
}
