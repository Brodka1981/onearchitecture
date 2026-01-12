using System;

namespace Aruba.Business.DTO.ExternalServices.Exentrica
{
    public class SpidIdentityDetails
    {
        public string AIDP { get; set; }
        public int Duration { get; set; }
        public Enums.AidpPersonType Type { get; set; }
        public Enums.AidpIdentityStates Status { get; set; }
        public DateTime ExpireUtcTime { get; set; }

        public SpidIdentityDetails() { }

        public SpidIdentityDetails(
            string aidp,
            int duration,
            Enums.AidpPersonType type,
            Enums.AidpIdentityStates status,
            DateTime expireUtcTime
            )
        {
            AIDP = aidp;
            Duration = duration;
            Type = type;
            Status = status;
            ExpireUtcTime = expireUtcTime;
        }
    }
}
