using System;

namespace Aruba.Business.Notifications.Model.ReadModel
{
    public sealed class SchedulerExecution
    {
        public int SchedulerExecutionsID { get; set; }
        public int SchedulerID { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool? IsSuccess { get; set; }
        public string WorkflowClassAssembly { get; set; }
        public string WorkflowClassName { get; set; }
        public string MessageBrokerRequest { get; set; }
        public string WorkflowResult { get; set; }
        public string Error { get; set; }
        public int? MessageID { get; set; }
        public string ServerIP { get; set; }
        public string ConsoleID { get; set; }
    }
}
