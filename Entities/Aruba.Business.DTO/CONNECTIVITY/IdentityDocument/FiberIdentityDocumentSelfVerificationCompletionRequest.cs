namespace Aruba.Business.DTO
{
    public class FiberIdentityDocumentSelfVerificationCompletionRequest
    {
        public string SessionId { get; set; }
        public string VerificationId { get; set; }
        public SecureString VerificationCode { get; set; }
    }
}
