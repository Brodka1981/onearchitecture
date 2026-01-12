using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.Office365.Schedulers
{
    public class WFSetOffice365ServicesAsDeleted : WorkflowBase<SetOffice365ServicesAsDeletedRequest, SetOffice365ServicesAsDeletedResult, NullWorkflowOperationValidator<SetOffice365ServicesAsDeletedRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFSetOffice365ServicesAsDeleted(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPSetOffice365ServicesAsDeleted(this.Parameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }


    }
}
