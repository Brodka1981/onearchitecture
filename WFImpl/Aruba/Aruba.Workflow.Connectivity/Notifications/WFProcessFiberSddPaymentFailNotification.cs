using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFProcessFiberSddPaymentFailNotification : WorkflowBase<DTO.ProcessFiberSddPaymentFailNotificationParameter, ReadModel.ProcessFiberSddPaymentFailNotificationResult, NullWorkflowOperationValidator<DTO.ProcessFiberSddPaymentFailNotificationParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFProcessFiberSddPaymentFailNotification(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.ProcessFiberSddPaymentFailNotificationParameter operationParameter = Parameter;

            steps.Add(new OPProcessFiberSddPaymentFailNotification(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}