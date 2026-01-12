namespace Aruba.Business.DTO.ExternalServices.Response.Excentrica
{
    public class SetIdentityCredentialStatusResponse : BaseResponse
    {
        public SetIdentityCredentialStatusResponse(
         bool success,
         string errorCode,
         string errorMessage
            ) : base(success, errorCode, errorMessage) { }
    }
}
