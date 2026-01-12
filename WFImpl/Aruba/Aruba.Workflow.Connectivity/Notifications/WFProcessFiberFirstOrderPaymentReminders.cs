using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFProcessFiberFirstOrderPaymentReminders : WorkflowBase<DTO.ProcessFiberFirstOrderPaymentRemindersParameter, ReadModel.ProcessFiberFirstOrderPaymentRemindersResult, NullWorkflowOperationValidator<DTO.ProcessFiberFirstOrderPaymentRemindersParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFProcessFiberFirstOrderPaymentReminders(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.ProcessFiberFirstOrderPaymentRemindersParameter operationParameter = Parameter;

            steps.Add(new OPProcessFiberFirstOrderPaymentReminders(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}