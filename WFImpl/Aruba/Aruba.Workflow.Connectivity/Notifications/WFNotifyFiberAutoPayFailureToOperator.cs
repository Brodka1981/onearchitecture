using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFNotifyFiberAutoPayFailureToOperator : WorkflowBase<DTO.FiberAutoPayFailureOperatorNotification, ReadModel.FiberAutoPayFailureOperatorNotificationResult, NullWorkflowOperationValidator<DTO.FiberAutoPayFailureOperatorNotification>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public WFNotifyFiberAutoPayFailureToOperator(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.FiberAutoPayFailureOperatorNotification operationParameter = Parameter;

            steps.Add(new OPNotifyFiberAutoPayFailureToOperator(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}