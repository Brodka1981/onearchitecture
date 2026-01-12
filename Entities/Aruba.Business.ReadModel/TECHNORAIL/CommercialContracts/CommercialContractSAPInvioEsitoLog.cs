using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
   public class CommercialContractSAPInvioEsitoLog
    {
        public int IDLog { get; set; }
        public int IDRichiesta { get; set; }
        public string ErroreInvioEsito { get; set; }
        public DateTime? DataInvioEsito { get; set; }
        public string ParametriEsito { get; set; }
    }
}
