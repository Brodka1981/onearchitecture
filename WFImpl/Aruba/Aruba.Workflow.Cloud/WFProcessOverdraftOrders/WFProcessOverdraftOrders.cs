using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Cloud
{
    public class WFProcessOverdraftOrders : WorkflowBase<DTO.ProcessOverdraftOrders, RM.ProcessOverdraftOrdersResult, NullWorkflowOperationValidator<DTO.ProcessOverdraftOrders>>
    {
        public override bool CanReverse { get { return false; } }

        public override bool CanRetry { get { return true; } }

        public WFProcessOverdraftOrders(MessageBrokerRequest message) : base(message)
        {
        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var ops = new ObservableCollection<IOperationBase>();
            ops.Add(new OPProcessOverdraftOrders(Parameter));
            return ops;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
