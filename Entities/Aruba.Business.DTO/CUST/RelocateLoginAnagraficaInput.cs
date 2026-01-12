using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class RelocateLoginAnagraficaInput
    {
        public int IdLogin { get; set; }        
        public int NewIdAnagrafica { get; set; }
    }
}
