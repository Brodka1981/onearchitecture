namespace Aruba.Business.ReadModel
{
    public class DeviceAutomaticPaymentsAuthorizationResult
    {
        public string TransactionId { get; set; }
        public State? AuthorizationState { get; set; }
        public string RedirectUrl { get; set; }

        public enum State
        {
            NotRequired,
            Required,
            Completed
        }
    }
}