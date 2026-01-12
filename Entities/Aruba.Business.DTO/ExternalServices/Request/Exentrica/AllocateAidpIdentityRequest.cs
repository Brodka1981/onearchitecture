using Aruba.Business.DTO.Enums;
using Aruba.Business.DTO.ExternalServices.Exentrica;

namespace Aruba.Business.DTO.ExternalServices.Request.Exentrica
{
    public class AllocateAidpIdentityRequest
    {
        public AidpRecognitionType DeVisuType { get; }
        public AidpCustomerData Customer { get; }
        public string IdpCode { get; }
        public string Domain { get; }
        public string ExternalId { get; }
        public int DurataContrattuale { get; }
        public int ServiceId { get; }
        public int Duration { get; }
        public SpidUnderageProvisioningData SubAccountData { get; }

        public int LevelRecognitionSpid { get; }

        public AllocateAidpIdentityRequest(
            int serviceId,
            int duration,
            int durataContrattuale,
            string idpCode,
            string domain,
            string externalId,
            int levelRecognitionSpid,
            AidpRecognitionType deVisuType,
            AidpCustomerData customer,
            SpidUnderageProvisioningData subAccountData = null
            )
        {
            ServiceId = serviceId;
            Duration = duration;
            DurataContrattuale = durataContrattuale;
            IdpCode = idpCode;
            Domain = domain;
            ExternalId = externalId;
            DeVisuType = deVisuType;
            Customer = customer;
            LevelRecognitionSpid = levelRecognitionSpid;
            SubAccountData = subAccountData;
        }
    }
}
