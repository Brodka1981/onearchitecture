namespace Aruba.Business.Infrastructure.Model.ReadModel.MessageBroker
{
    public class WebApiExecStat
    {
        public string Request_Controller { get; set; }
        public string Request_Action { get; set; }
        public int? CountRows { get; set; }
        public double? AvgExecutionTime { get; set; }
        public double? MaxExecutionTime { get; set; }
        public double? MinExecutionTime { get; set; }
    }
}
