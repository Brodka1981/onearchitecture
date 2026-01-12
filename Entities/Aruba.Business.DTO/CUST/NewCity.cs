using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class NewCity
    {
        public string Name { get; set; }
        public string ProvinceCode { get; set; }
        public int IDRegione { get; set; }
        public string IstatCode { get; set; }
        public string CodiceCatastale { get; set; }
        public string CAP { get; set; }
        public string Prefix { get; set; }
        public bool IsSuppressed { get; set; }
        public string Username { get; set; }
        public bool IsCommSys { get; set; }
    }
}
