using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFProcessFiberMiseRequestExpirationReminders : WorkflowBase<DTO.ProcessFiberMiseRequestExpirationRemindersParameter, ReadModel.ProcessFiberMiseRequestExpirationRemindersResult, NullWorkflowOperationValidator<DTO.ProcessFiberMiseRequestExpirationRemindersParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFProcessFiberMiseRequestExpirationReminders(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.ProcessFiberMiseRequestExpirationRemindersParameter operationParameter = Parameter;

            steps.Add(new OPProcessFiberMiseRequestExpirationReminders(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}