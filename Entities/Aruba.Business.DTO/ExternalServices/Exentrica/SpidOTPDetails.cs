using System;

namespace Aruba.Business.DTO.ExternalServices.Exentrica
{
    public class SpidOTPDetails : SpidCredentialBase
    {
        public string Serial { get; set; }

        public Enums.AidpLevelType LevelType { get { return Enums.AidpLevelType.SPID2; } }

        public SpidOTPDetails() { }

        public SpidOTPDetails(
            int credentialID,
            string credentialDescription,
            Enums.AidpCredentialStates status,
            Enums.SpidCredentialType deviceType,
            DateTime expireUtcTime,
            string serial
            ) : base(credentialID, credentialDescription, status, deviceType, expireUtcTime)
        {
            Serial = serial;
        }
    }
}
