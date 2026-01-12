using Aruba.Business.DTO.Enums;
using System;

namespace Aruba.Business.DTO.ExternalServices.Request.Exentrica
{
    public class AddOtpDeviceRequest
    {
        public AidpDeviceType DeviceType { get; }
        public int DurationInYears { get; }
        public string IdentityId { get; }
        public DateTime? ExpirationDate { get; set; }

        public AddOtpDeviceRequest(
            AidpDeviceType deviceType,
            int durationInYears,
            string identityId,
            DateTime? expirationDate = null
            )
        {
            DeviceType = deviceType;
            DurationInYears = durationInYears;
            IdentityId = identityId;
            ExpirationDate = expirationDate;

            if (ExpirationDate.HasValue)
            {
                DurationInYears = 0;
            }
        }
    }
}
