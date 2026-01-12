using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using Aruba.Business.DTO;
using Aruba.Business.ReadModel;

namespace Aruba.Workflow.Office365.Schedulers
{
    public class WFSendAdminAlertOffice365Email : WorkflowBase<SendAdminAlertOffice365Email, PostNotificationEventResult, NullWorkflowOperationValidator<SendAdminAlertOffice365Email>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFSendAdminAlertOffice365Email(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPSendAdminAlertOffice365Email(operationPar));
            return steps;
        }
        
        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
