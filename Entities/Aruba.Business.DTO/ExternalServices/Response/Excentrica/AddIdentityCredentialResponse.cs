namespace Aruba.Business.DTO.ExternalServices.Response.Excentrica
{
    public class AddIdentityCredentialResponse : BaseResponse
    {
        public int? CredentialId { get; }

        public AddIdentityCredentialResponse(
              bool success,
            string errorCode,
            string errorMessage,
            int? credentialId
            ) : base(success, errorCode, errorMessage)
        {
            CredentialId = credentialId;
        }

    }
}
