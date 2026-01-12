using System;

namespace Aruba.Business.DTO.ExternalServices.Request.Exentrica
{
    public class RenewIdentityCredentialRequest
    {
        public int DurataCredenziale { get; }

        public int IdCredenziale { get; }

        public string IdSpid { get; }
        public string Mode { get; }

        public DateTime? DataScadenzaCredenziale { get; set; }


        public RenewIdentityCredentialRequest(
            string idSpid,
            int idCredenziale,
            int durataCredenziale,
            DateTime? dataScadenzaCredenziale = null,
            string mode=null
            )
        {
            IdSpid = idSpid;
            IdCredenziale = idCredenziale;
            DurataCredenziale = durataCredenziale;
            DataScadenzaCredenziale = dataScadenzaCredenziale;
            Mode = mode;

            if (dataScadenzaCredenziale.HasValue) DurataCredenziale = 0;
        }
    }
}
