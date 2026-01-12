using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Office365.Management.Operations;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.Office365.Management
{
    public class WFGetMicrosoftRefreshTokenUrl : WorkflowBase<Office365MicrosoftRefreshTokenUrl, Office365MicrosoftRefreshTokenUrlResult, NullWorkflowOperationValidator<Office365MicrosoftRefreshTokenUrl>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFGetMicrosoftRefreshTokenUrl(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPGetMicrosoftRefreshTokenUrl(this.Parameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
