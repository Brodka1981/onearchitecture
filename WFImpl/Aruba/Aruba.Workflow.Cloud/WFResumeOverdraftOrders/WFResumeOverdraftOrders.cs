using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Cloud
{
    public class WFResumeOverdraftOrders : WorkflowBase<DTO.ResumeOverdraftOrders, 
        RM.ResumeOverdraftOrdersResult, NullWorkflowOperationValidator<DTO.ResumeOverdraftOrders>>
    {
        public override bool CanReverse { get { return false; } }

        public override bool CanRetry { get { return true; } }

        public WFResumeOverdraftOrders(MessageBrokerRequest message) : base(message)
        {
        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var ops = new ObservableCollection<IOperationBase>();
            ops.Add(new OPResumeOverdraftOrders(Parameter));
            return ops;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
