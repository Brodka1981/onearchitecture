namespace Aruba.Business.DTO.ExternalServices.Response.Excentrica
{
    public class RenewIdentityCredentialResponse
    {
        public bool Success { get; }

        public string Status { get; }

        public int Code { get; }

        public string Message { get; }

        public RenewIdentityCredentialResponse(
            int code,
            string status,
            string message
            )
        {
            Success = !string.IsNullOrWhiteSpace(status) && status.Equals("OK") && code.Equals(0);
            Code = code;
            Status = status;
            Message = message;
        }

    }
}
