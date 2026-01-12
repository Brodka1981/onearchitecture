using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.TECHNORAIL.Sms
{
    public class SMSServiceUser
    {
        public int? IDSmsMobyt { get; set; }
        public int? IDSubAccount { get; set; }
        public int? LoginID { get; set; }
        public object Login { get; set; }
        public string Email { get; set; }
        public int IDAnagrafica { get; set; }
        public string Nome { get; set; }
        public string CognomeRS { get; set; }
        public string CodiceFiscale { get; set; }
        public string PartitaIVA { get; set; }
        public string Comune { get; set; }
        public string Indirizzo { get; set; }
        public string Cap { get; set; }
        public string Provincia { get; set; }
        public string Tel { get; set; }
        public string Cell { get; set; }
        public string UsernameMobyt { get; set; }
        public string MailDiRegistrazione { get; set; }
    }
}
