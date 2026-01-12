using System.Collections.ObjectModel;
using Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Business.DTO;

namespace Aruba.Workflow.Sms
{
    public class WFSendExpirationAlert : WorkflowBase<SendExpirationAlertParameter, ProfileSchedulerResult, NullWorkflowOperationValidator<SendExpirationAlertParameter>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public WFSendExpirationAlert(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>();
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }

        public override void ExecuteNextWorkflowAsync()
        {
            //executing the real wf as async to avoid rabbit mq timeouts.
            base.ExecuteWorkflowAsync(
                workflowClassAssembly: "Aruba.Workflow.Sms",
                workflowClassName: "Aruba.Workflow.Sms.WFSendExpirationAlertInternal",
                par: Parameter);
        }
    }
}