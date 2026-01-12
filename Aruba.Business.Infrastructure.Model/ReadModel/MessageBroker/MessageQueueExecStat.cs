namespace Aruba.Business.Infrastructure.Model.ReadModel.MessageBroker
{
    public class MessageQueueExecStat
    {
        public string WorkflowClassName { get; set; }
        public int? CountRows { get; set; }
        public double? AvgQueueTime { get; set; }
        public double? MaxQueueTime { get; set; }
        public double? MinQueueTime { get; set; }
        public double? AvgExecutionTime { get; set; }
        public double? MaxExecutionTime { get; set; }
        public double? MinExecutionTime { get; set; }
    }
}
