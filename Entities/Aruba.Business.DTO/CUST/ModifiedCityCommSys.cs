using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class ModifiedCityCommSys
    {
        public int IDProvince { get; set; }
        public string CodiceCatastaleOld { get; set; }
        public string CodiceCatastaleNew { get; set; }

        public bool IsSuppressed { get; set; }
    }
}
