using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using ReadModel = Aruba.Business.ReadModel;
using DTO = Aruba.Business.DTO;
using Aruba.Workflow.Connectivity.EmptyIntervention.Operations;

namespace Aruba.Workflow.Connectivity.EmptyIntervention
{
    public class WFUpdatePin: WorkflowBase<DTO.FiberServiceEmptyInterventionUpdatePinRequest, ReadModel.FiberServiceEmptyInterventionUpdatePinResponse, NullWorkflowOperationValidator<DTO.FiberServiceEmptyInterventionUpdatePinRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFUpdatePin(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            DTO.FiberServiceEmptyInterventionUpdatePinRequest operationParameter = Parameter;

            var steps = new ObservableCollection<IOperationBase>
            {
                new OPUpdatePin(operationParameter)
            };

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}