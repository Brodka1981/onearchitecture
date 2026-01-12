using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFUpdateFiberRouterReturn : WorkflowBase<DTO.UpdateFiberRouterReturnRequest, ReadModel.UpdateFiberRouterReturnResult, WFUpdateFiberRouterReturnValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFUpdateFiberRouterReturn(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.UpdateFiberRouterReturnRequest operationParameter = Parameter;

            steps.Add(new OPUpdateFiberRouterReturn(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}