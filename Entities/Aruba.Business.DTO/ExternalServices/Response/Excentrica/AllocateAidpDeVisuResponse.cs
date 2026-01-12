namespace Aruba.Business.DTO.ExternalServices.Response.Excentrica
{
    public class AllocateAidpDeVisuResponse : BaseResponse
    {
        public string IdentityId { get; }

        public AllocateAidpDeVisuResponse(
         bool success,
         string errorCode,
         string errorMessage,
         string identityId
         ) : base(success, errorCode, errorMessage)
        {
            IdentityId = identityId;
        }
    }
}
