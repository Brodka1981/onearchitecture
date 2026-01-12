namespace Aruba.Business.ReadModel
{
    public class FiberIdentityDocumentSelfVerificationCompletionResult
    {
        public Result VerificationResult { get; set; }

        public enum Result
        {
            Completed = 1,
            Invalid,
            Failed,
            Expired
        }
    }
}
