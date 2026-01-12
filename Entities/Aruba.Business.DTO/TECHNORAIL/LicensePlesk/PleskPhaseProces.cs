using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class PleskPhaseProces
    {
        public int IDPleskLicense { get; set; }
        public int NumeroFase { get; set; }
        public string ModelBrokerRequest { get; set; }
        public bool Evaso { get; set; } = false;
        public int? NumeroTentativi { get; set; } = null;
        public string MsgElaborazione { get; set; } = string.Empty;
    }
}
