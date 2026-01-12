using Aruba.Business.DTO.Enums;
using System;

namespace Aruba.Business.DTO.ExternalServices.Request.Exentrica
{
    public class AddIdentityCredentialRequest
    {
        public int DurataCredenziale { get; }
        public int IdCredenzialeSostituita { get; }
        public string SpidId { get; }
        public string SerialeSmartcard { get; }
        public System.DateTime? ScadenzaSupporto { get; }
        public AidpTokenType TipoToken { get; }
        public AidpCredentialType TipoCredenziale { get; }

        public DateTime? ExpirationDate { get; set; }

        public AddIdentityCredentialRequest(
                string spidId,
                int idCredenzialeSostituita,
                int durataCredenziale,
                string serialeSmartcard,
                System.DateTime? scadenzaSupporto,
                AidpTokenType tipoToken,
                AidpCredentialType tipoCredenziale,
                DateTime? expirationDate
            )
        {
            DurataCredenziale = durataCredenziale;
            IdCredenzialeSostituita = idCredenzialeSostituita;
            SpidId = spidId;
            SerialeSmartcard = serialeSmartcard;
            ScadenzaSupporto = scadenzaSupporto;
            TipoToken = tipoToken;
            TipoCredenziale = tipoCredenziale;
            ExpirationDate = expirationDate;

            if (ExpirationDate.HasValue) DurataCredenziale = 0;
        }

    }
}
