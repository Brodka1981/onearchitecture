using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CityITA
    {   
        public int IDComuni { get; set; }
        public Nullable<int> IDProvince { get; set; }
        public string Nome { get; set; }
        public string CodiceIstat { get; set; }
        public string CodiceCatastale { get; set; }
        public string CAP { get; set; }
        public string Prefisso { get; set; }
        public bool Soppresso { get; set; }
    }
}
