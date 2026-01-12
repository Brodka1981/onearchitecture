using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractsSAPOrigin: CommercialContract
    {
        public bool IsContractSAP { get; set; }//contratto SAP true se esistono richieste di integrazione
        public bool IsContractExported { get; set; } //contratto PCC exportato su SAP
    }
}
