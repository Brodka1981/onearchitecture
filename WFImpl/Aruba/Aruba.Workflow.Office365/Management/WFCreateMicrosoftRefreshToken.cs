using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Office365.Management.Operations;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.Office365.Management
{
    public class WFCreateMicrosoftRefreshToken : WorkflowBase<Office365CreateMicrosoftRefreshToken, Office365CreateMicrosoftRefreshTokenResult, NullWorkflowOperationValidator<Office365CreateMicrosoftRefreshToken>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFCreateMicrosoftRefreshToken(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPCreateMicrosoftRefreshToken(this.Parameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
