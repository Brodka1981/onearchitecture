namespace Aruba.Business.Infrastructure.Model.ReadModel.MessageBroker
{
    public class SlowMessageQueue
    {
        public int MessageID { get; set; }
        public string WorkflowClassAssembly { get; set; }
        public string WorkflowClassName { get; set; }
        public bool IsAsync { get; set; }
        public bool IsProcessed { get; set; }
        public bool? IsSuccess { get; set; }
        public bool IsRunning { get; set; }
        public bool? IsToRetry { get; set; }
        public int? NextAttempDelaySec { get; set; }
        public int? CurrentStep { get; set; }
        public int? TotalSteps { get; set; }
        public int? CurrentAttemp { get; set; }
        public int? MaxAttemps { get; set; }
        public bool IsReversing { get; set; }
        public bool? HasError { get; set; }
        public bool? HasReverseError { get; set; }
        public bool? IsReversed { get; set; }
        public System.DateTime InsertDate { get; set; }
        public System.DateTime? UpdateDate { get; set; }
        public System.DateTime? StartDate { get; set; }
        public System.DateTime? EndDate { get; set; }
        public string AppName { get; set; }
        public string RequestID { get; set; }
    }
}
