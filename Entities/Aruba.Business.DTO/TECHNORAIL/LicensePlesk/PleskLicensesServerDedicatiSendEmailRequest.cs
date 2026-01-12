using System;
using System.Collections.Generic;


namespace Aruba.Business.DTO
{
    public class PleskLicensesServerDedicatiSendEmailRequest
    {
        public string TabServizio { get; set; }
        public int IDServizio { get; set; }
        public int IDOrdine { get; set; }
        public int IDLicenzaMadre { get; set; }
        public string CodiceLicenza { get; set; }
        public string EmailCliente { get; set; }
    }
}
