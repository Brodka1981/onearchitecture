using System;

namespace Aruba.Business.DTO.TECHNORAIL.ESecurity.Conventions
{
    public class UserEnabledConventionCheckRequestInternal
    {
        public int ServiceTypeId { get; private set; }
        public string ConventionCode { get; private set; }
        public OwnerDataInternal OwnerData { get; private set; }

        public UserEnabledConventionCheckRequestInternal(int serviceTypeId, string conventionCode, OwnerData ownerData)
        {
            if (serviceTypeId <= 0) throw new ArgumentOutOfRangeException(nameof(serviceTypeId));

            if (string.IsNullOrWhiteSpace(conventionCode))
                throw new ArgumentException(@"Value cannot be null or whitespace.", nameof(conventionCode));

            if (ownerData == null) throw new ArgumentNullException(nameof(ownerData));

            ServiceTypeId = serviceTypeId;
            ConventionCode = conventionCode;
            OwnerData = new OwnerDataInternal(ownerData.Email);
        }
    }
}
