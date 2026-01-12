namespace Aruba.Business.ReadModel
{
    public class FiberUnpaidRenewOperatorNotificationResult
    {
        public string ProcessingDetails { get; set; }
        public bool IsAlreadyProcessed { get; set; }
        public bool IsAlreadyEnqueued { get; set; }
        public bool IsAlreadyPaid { get; set; }
    }
}