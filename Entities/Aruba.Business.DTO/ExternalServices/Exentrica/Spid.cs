using System.Collections.Generic;

namespace Aruba.Business.DTO.ExternalServices.Exentrica
{
    public class Spid
    {
        public Enums.AidpRecognitionType IdentificationType { get; set; }
        public SpidIdentityDetails Identity { get; set; }
        public SpidIdentityRenewabilityData SpidIdentityRenewabilityData { get; set; }
        public SpidDvoDetails DevisuDetails { get; set; }
        public IEnumerable<SpidCredentialBase> CredentialBases { get; set; }
        public IEnumerable<SpidOTPDetails> OTPs { get; set; }
        public IEnumerable<SpidL3Details> L3s { get; set; }

        public Spid() { }

        public Spid(
            SpidIdentityDetails identity,
            IEnumerable<SpidCredentialBase> credentialBases,
            IEnumerable<SpidOTPDetails> otps,
            IEnumerable<SpidL3Details> l3s,
            SpidDvoDetails devisu,
            SpidIdentityRenewabilityData renewabilityData
            )
        {
            Identity = identity;
            CredentialBases = credentialBases;
            OTPs = otps;
            L3s = l3s;
            DevisuDetails = devisu;
            SpidIdentityRenewabilityData = renewabilityData;
        }

        public Spid(Enums.AidpRecognitionType identificationType, SpidIdentityDetails identity, IEnumerable<SpidCredentialBase> credentialBases, IEnumerable<SpidOTPDetails> otps, IEnumerable<SpidL3Details> l3s, SpidDvoDetails devisu, SpidIdentityRenewabilityData renewabilityData) : this(identity, credentialBases, otps, l3s, devisu, renewabilityData)
        {
            IdentificationType = identificationType;
        }
    }
}
