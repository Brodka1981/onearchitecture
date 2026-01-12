using Aruba.Business.DTO.Enums;

namespace Aruba.Business.ReadModel
{
    public class IdentitySpidSubAccount
    {
        public int ServiceId { get; }
        public int ServiceStatusID { get; }
        public string IdentityId { get; }
        public SpidIdentityType Code { get; }

        public IdentitySpidSubAccount(
        int serviceId,
        int serviceStatusID,
        string identityId,
        SpidIdentityType code
        )
        {
            ServiceId = serviceId;
            ServiceStatusID = serviceStatusID;
            IdentityId = identityId;
            Code = code;
        }
    }
}
