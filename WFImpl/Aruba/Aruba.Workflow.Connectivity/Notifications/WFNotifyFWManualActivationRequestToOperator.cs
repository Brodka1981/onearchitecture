using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFNotifyFWManualActivationRequestToOperator : WorkflowBase<DTO.FWManualActivationRequestOperatorNotification, ReadModel.FWManualActivationRequestOperatorNotificationResult, NullWorkflowOperationValidator<DTO.FWManualActivationRequestOperatorNotification>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public WFNotifyFWManualActivationRequestToOperator(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.FWManualActivationRequestOperatorNotification operationParameter = Parameter;

            steps.Add(new OPNotifyFWManualActivationRequestToOperator(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}