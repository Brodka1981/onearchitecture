using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.Office365.Schedulers
{
    public class WFSendUpgradedOffice365Email : WorkflowBase<SendUpgradedOffice365EmailInfo, PostNotificationEvent, NullWorkflowOperationValidator<SendUpgradedOffice365EmailInfo>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFSendUpgradedOffice365Email(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPGetUpgradedOffice365Data(this.Parameter));
            
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}