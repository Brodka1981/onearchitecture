using System;

namespace Aruba.Business.DTO.ExternalServices.Exentrica
{
    public class SpidCredentialBase
    {
        public int CredentialID { get; set; }
        public string CredentialDescription { get; set; }
        public Enums.AidpCredentialStates Status { get; set; }
        public Enums.SpidCredentialType DeviceType { get; set; }
        public DateTime ExpireUtcTime { get; set; }

        public SpidCredentialBase() { }

        public SpidCredentialBase(
            int credentialID,
            string credentialDescription,
            Enums.AidpCredentialStates status,
            Enums.SpidCredentialType deviceType,
            DateTime expireUtcTime
            )
        {
            Status = status;
            CredentialID = credentialID;
            CredentialDescription = credentialDescription;
            DeviceType = deviceType;
            ExpireUtcTime = expireUtcTime;
        }
    }
}
