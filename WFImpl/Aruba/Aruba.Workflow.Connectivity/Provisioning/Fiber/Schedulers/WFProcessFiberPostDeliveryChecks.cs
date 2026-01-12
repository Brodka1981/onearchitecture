using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFProcessFiberPostDeliveryChecks : WorkflowBase<DTO.ProcessFiberPostDeliveryChecksParameter, ReadModel.ProcessFiberPostDeliveryChecksResult, NullWorkflowOperationValidator<DTO.ProcessFiberPostDeliveryChecksParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFProcessFiberPostDeliveryChecks(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.ProcessFiberPostDeliveryChecksParameter operationParameter = Parameter;

            steps.Add(new OPProcessFiberPostDeliveryChecks(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}