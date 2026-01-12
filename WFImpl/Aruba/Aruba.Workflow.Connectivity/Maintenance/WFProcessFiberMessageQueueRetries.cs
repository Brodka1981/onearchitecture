using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFProcessFiberMessageQueueRetries : WorkflowBase<DTO.ProcessFiberMessageQueueRetriesParameter, ReadModel.ProcessFiberMessageQueueRetriesResult, NullWorkflowOperationValidator<DTO.ProcessFiberMessageQueueRetriesParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFProcessFiberMessageQueueRetries(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.ProcessFiberMessageQueueRetriesParameter operationParameter = Parameter;

            steps.Add(new OPProcessFiberMessageQueueRetries(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}