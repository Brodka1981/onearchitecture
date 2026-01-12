using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class PleskLicensesServerDedicatiRichiesteInfo
    {
        public int IDRichiesta { get; set; }
        public int? IDServizio { get; set; }
        public string TabServizio { get; set; }
        public int? IDPleskLicense { get; set; }
        public int? IDOrdine { get; set; }
        public bool? InvioEMail { get; set; }
        public string EmailCliente { get; set; }
        public bool? StatoRichiesta { get; set; }
        public string ErroreRichiesta { get; set; }
        public bool? StatoInvioEmail { get; set; }
        public string ErroreInvioEmail { get; set; }
    }
}
