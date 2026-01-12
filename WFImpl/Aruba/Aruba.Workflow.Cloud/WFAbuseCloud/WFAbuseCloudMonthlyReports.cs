using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.Cloud
{
    public class WFAbuseCloudMonthlyReports : WorkflowBase<AbuseCloudMonthlyReport, bool?, NullWorkflowOperationValidator<AbuseCloudMonthlyReport>>
    {
        public override bool CanReverse => false;

        public override bool CanRetry => false;

        public WFAbuseCloudMonthlyReports(MessageBrokerRequest message) : base(message)
        {

        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }

        public override void ExecuteNextWorkflowAsync()
        {
            ExecuteWorkflowAsync("Aruba.Workflow.Cloud",
                "Aruba.Workflow.Cloud.WFAbuseCloudMonthlyReportsAsync",
                this.Parameter);
        }
    }
}
