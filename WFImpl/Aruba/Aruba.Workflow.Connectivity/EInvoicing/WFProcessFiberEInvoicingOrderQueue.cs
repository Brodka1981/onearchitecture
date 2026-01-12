using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFProcessFiberEInvoicingOrderQueue : WorkflowBase<DTO.ProcessFiberEInvoicingOrderQueueParameter, ReadModel.ProcessFiberEInvoicingOrderQueueResult, NullWorkflowOperationValidator<DTO.ProcessFiberEInvoicingOrderQueueParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFProcessFiberEInvoicingOrderQueue(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            DTO.ProcessFiberEInvoicingOrderQueueParameter operationParameter = Parameter;

            steps.Add(new OPProcessFiberEInvoicingOrderQueue(operationParameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
