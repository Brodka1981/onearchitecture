namespace Aruba.Business.ReadModel
{
    public class ForceFiberMessageQueueRetryResult
    {
        public int? NewMessageId { get; set; }
        public string NewExecutionResult { get; set; }
    }
}