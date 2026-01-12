using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFProcessFiberRouterDeliveries : WorkflowBase<DTO.ProcessFiberRouterDeliveriesParameter, ReadModel.ProcessFiberRouterDeliveriesResult, NullWorkflowOperationValidator<DTO.ProcessFiberRouterDeliveriesParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFProcessFiberRouterDeliveries(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.ProcessFiberRouterDeliveriesParameter operationParameter = Parameter;

            steps.Add(new OPProcessFiberRouterDeliveries(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}