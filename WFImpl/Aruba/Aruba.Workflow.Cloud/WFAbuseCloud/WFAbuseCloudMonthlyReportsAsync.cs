using System.Collections.ObjectModel;
using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.Cloud
{
    public class WFAbuseCloudMonthlyReportsAsync : WorkflowBase<AbuseCloudMonthlyReport, bool?, NullWorkflowOperationValidator<AbuseCloudMonthlyReport>>
    {
        public WFAbuseCloudMonthlyReportsAsync(MessageBrokerRequest message) : base(message)
        {
        }

        public override bool CanReverse { get { return false; ; } }
        public override bool CanRetry { get { return true; ; } }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPAbuseCloudMonthlyReports(Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}