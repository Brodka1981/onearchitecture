using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using ReadModel = Aruba.Business.ReadModel;
using DTO = Aruba.Business.DTO;
using Aruba.Workflow.Connectivity.EmptyIntervention.Operations;

namespace Aruba.Workflow.Connectivity.EmptyIntervention
{
    public class WFCreateOrders : WorkflowBase<DTO.FiberServiceEmptyInterventionCreateOrdersParameters, ReadModel.FiberServiceEmptyInterventionCreateOrdersResult, NullWorkflowOperationValidator<DTO.FiberServiceEmptyInterventionCreateOrdersParameters>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFCreateOrders(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            DTO.FiberServiceEmptyInterventionCreateOrdersParameters operationParameter = Parameter;

            var steps = new ObservableCollection<IOperationBase>
            {
                new OPCreateOrders(operationParameter)
            };

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}