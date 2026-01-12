using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFNotifyFiberSddPaymentFailToOperator : WorkflowBase<DTO.FiberSddPaymentFailOperatorNotification, ReadModel.FiberSddPaymentFailOperatorNotificationResult, NullWorkflowOperationValidator<DTO.FiberSddPaymentFailOperatorNotification>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public WFNotifyFiberSddPaymentFailToOperator(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.FiberSddPaymentFailOperatorNotification operationParameter = Parameter;

            steps.Add(new OPNotifyFiberSddPaymentFailToOperator(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}