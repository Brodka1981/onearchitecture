namespace Aruba.Business.ReadModel
{
    public class FiberIdentityDocumentSelfVerificationRequestResult
    {
        public string VerificationId { get; set; }
        public Result VerificationResult { get; set; }

        public enum Result
        {
            Requested = 1,
            Completed,
            BlockedByFrequency,
            BlockedByAmount
        }
    }
}
