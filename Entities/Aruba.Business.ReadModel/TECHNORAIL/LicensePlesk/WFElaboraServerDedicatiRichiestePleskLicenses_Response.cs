using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class WFElaboraServerDedicatiRichiestePleskLicenses_Response
    {
        public List<WFElaboraServerDedicatiRichiestePleskLicenses_DataProcessed> DataProcessed { get; set; }

        public WFElaboraServerDedicatiRichiestePleskLicenses_Response()
        {
            DataProcessed = new List<WFElaboraServerDedicatiRichiestePleskLicenses_DataProcessed>();
        }
    }

    public class WFElaboraServerDedicatiRichiestePleskLicenses_DataProcessed
    {
        public int IDRichiesta { get; set; }
        public int IDServizio { get; set; }
        public string TabServizio { get; set; }
        public int IDOrdine { get; set; }
        public bool StatoRichiesta { get; set; }
        public string ErroreRichiesta { get; set; }
        public bool StatoInvioEmail { get; set; }
        public string ErroreInvioEmail { get; set; }
        public bool Success { get; set; }
        public string Error { get; set; }
    }
}
