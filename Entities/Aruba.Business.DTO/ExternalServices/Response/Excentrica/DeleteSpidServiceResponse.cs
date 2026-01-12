namespace Aruba.Business.DTO.ExternalServices.Response.Excentrica
{
    public class DeleteSpidServiceResponse : BaseResponse
    {
        public DeleteSpidServiceResponse(bool success, string errorCode, string errorMessage)
            : base(success, errorCode, errorMessage) {}
    }
}
