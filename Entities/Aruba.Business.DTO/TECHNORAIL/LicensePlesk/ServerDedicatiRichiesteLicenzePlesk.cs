using System;
using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class ServerDedicatiRichiesteLicenzePlesk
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
