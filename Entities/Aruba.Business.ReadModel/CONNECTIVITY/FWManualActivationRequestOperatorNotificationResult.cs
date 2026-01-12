namespace Aruba.Business.ReadModel
{
    public class FWManualActivationRequestOperatorNotificationResult
    {
        public string ProcessingDetails { get; set; }
        public bool IsAlreadyProcessed { get; set; }
        public bool IsAlreadyEnqueued { get; set; }
        public bool IsActivationAlreadyStarted { get; set; }
    }
}