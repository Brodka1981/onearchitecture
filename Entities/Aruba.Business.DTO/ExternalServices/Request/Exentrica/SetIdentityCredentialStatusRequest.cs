using Aruba.Business.DTO.Enums;
namespace Aruba.Business.DTO.ExternalServices.Request.Exentrica
{
    public class SetIdentityCredentialStatusRequest
    {
        public string AIDP { get; }

        public int CredenzialeID { get; }

        public AidpCredentialStates StatoCredenziale { get; }

        public SpidCauseCredentialState CausaStatoCredenziale { get; }

        public SetIdentityCredentialStatusRequest(
            string aidp,
            int credenzialeID,
            AidpCredentialStates statoCredenziale,
            SpidCauseCredentialState causaStatoCredenziale
            )
        {
            AIDP = aidp;
            CredenzialeID = credenzialeID;
            StatoCredenziale = statoCredenziale;
            CausaStatoCredenziale = causaStatoCredenziale;
        }

    }
}
