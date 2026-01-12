using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.Office365.Schedulers
{
    public class WFCancelOffice365Orders : WorkflowBase<WFCancelOffice365OrdersRequest, WFCancelOffice365OrdersResponse, NullWorkflowOperationValidator<WFCancelOffice365OrdersRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFCancelOffice365Orders(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPCancelOffice365Orders(this.Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        { }
    }
}
