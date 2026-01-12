using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{ 
    public class ProvinceITA
    {    
        public int IDProvince { get; set; }
        public int IDRegioni { get; set; }
        public string Nome { get; set; }
        public string Sigla { get; set; }
        public bool Soppresso { get; set; }
        public string CodiceProvincia { get; set; }
    }
}
