using System;

namespace Aruba.Business.DTO.ExternalServices.Exentrica
{
    public class SpidL3Details : SpidCredentialBase
    {
        public string SerialSmartCard { get; set; }
        public Enums.AidpCertifiedType? CertifiedType { get; set; }
        public DateTime? ExpireCertified { get; set; }
        public Enums.AidpLevelType LevelType { get { return Enums.AidpLevelType.SPID3; } }

        public SpidL3Details() { }

        public SpidL3Details(
            int credentialID,
            string credentialDescription,
            Enums.AidpCredentialStates status,
            Enums.SpidCredentialType deviceType,
            DateTime expireUtcTime,
            string serialSmartCard,
            Enums.AidpCertifiedType? certifiedType,
            DateTime? expireCertified
            ) : base(credentialID, credentialDescription, status, deviceType, expireUtcTime)
        {
            SerialSmartCard = serialSmartCard;
            CertifiedType = certifiedType;
            ExpireCertified = expireCertified;
        }
    }
}
