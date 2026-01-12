using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using ReadModel = Aruba.Business.ReadModel;
using DTO = Aruba.Business.DTO;
using Aruba.Workflow.Connectivity.EmptyIntervention.Operations;

namespace Aruba.Workflow.Connectivity.EmptyIntervention
{
    public class WFCreatePin : WorkflowBase<DTO.FiberServiceEmptyInterventionCreatePinRequest, ReadModel.FiberServiceEmptyInterventionCreatePinResponse, NullWorkflowOperationValidator<DTO.FiberServiceEmptyInterventionCreatePinRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFCreatePin(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            DTO.FiberServiceEmptyInterventionCreatePinRequest operationParameter = Parameter;

            var steps = new ObservableCollection<IOperationBase>
            {
                new OPCreatePin(operationParameter)
            };

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}