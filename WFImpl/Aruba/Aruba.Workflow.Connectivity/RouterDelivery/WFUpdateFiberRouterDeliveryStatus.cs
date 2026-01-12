using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFUpdateFiberRouterDeliveryStatus : WorkflowBase<DTO.UpdateFiberRouterDeliveryStatusRequest, ReadModel.UpdateFiberRouterDeliveryStatusResult, NullWorkflowOperationValidator<DTO.UpdateFiberRouterDeliveryStatusRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFUpdateFiberRouterDeliveryStatus(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.UpdateFiberRouterDeliveryStatusRequest operationParameter = Parameter;

            steps.Add(new OPUpdateFiberRouterDeliveryStatus(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}