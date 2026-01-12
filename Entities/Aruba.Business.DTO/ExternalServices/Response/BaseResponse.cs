namespace Aruba.Business.DTO.ExternalServices.Response
{
    public class BaseResponse
    {
        public bool Success { get; }
        public string ErrorMessage { get; }
        public string ErrorCode { get; }

        public BaseResponse(
            bool success,
            string errorCode,
            string errorMessage
            )
        {
            Success = success;
            ErrorCode = errorCode;
            ErrorMessage = errorMessage;
        }
    }
}
