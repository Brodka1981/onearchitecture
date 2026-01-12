using Aruba.Business.DTO.Enums;

namespace Aruba.Business.DTO.ExternalServices.Request.Exentrica
{
    public class AllocateAidpDeVisuRequest
    {
        public string IdentityId { get; }
        public AidpRecognitionType DeVisuType { get; }

        public AllocateAidpDeVisuRequest(
            string identityId,
            AidpRecognitionType deVisuType
            )
        {
            IdentityId = identityId;
            DeVisuType = deVisuType;
        }
    }
}
