namespace Aruba.Business.DTO.ExternalServices.Response.Excentrica
{
    public class AllocateAidpIdentityResponse : BaseResponse
    {
        public string IdentityId { get; }
        public string EncryptedIdentityId { get; }
        public Enums.AidpIdentityStates? StateIdentity { get; }

        public AllocateAidpIdentityResponse(
           bool success,
         string errorCode,
         string errorMessage,
         string identityId,
         string encryptedIdentityId,
         Enums.AidpIdentityStates? stateIdentity
        ) : base(success, errorCode, errorMessage)
        {
            IdentityId = identityId;
            EncryptedIdentityId = encryptedIdentityId;
            StateIdentity = stateIdentity;
        }
    }
}
