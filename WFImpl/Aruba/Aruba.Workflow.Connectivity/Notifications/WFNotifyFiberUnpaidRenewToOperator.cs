using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFNotifyFiberUnpaidRenewToOperator : WorkflowBase<DTO.FiberUnpaidRenewOperatorNotification, ReadModel.FiberUnpaidRenewOperatorNotificationResult, NullWorkflowOperationValidator<DTO.FiberUnpaidRenewOperatorNotification>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public WFNotifyFiberUnpaidRenewToOperator(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.FiberUnpaidRenewOperatorNotification operationParameter = Parameter;

            steps.Add(new OPNotifyFiberUnpaidRenewToOperator(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}