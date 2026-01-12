using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFFetchFiberServiceRevertedSddOrders : WorkflowBase<DTO.FetchFiberServiceRevertedSddOrdersParameter, ReadModel.FetchFiberServiceRevertedSddOrdersResult, NullWorkflowOperationValidator<DTO.FetchFiberServiceRevertedSddOrdersParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFFetchFiberServiceRevertedSddOrders(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.FetchFiberServiceRevertedSddOrdersParameter operationParameter = Parameter;

            steps.Add(new OPFetchFiberServiceRevertedSddOrders(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}