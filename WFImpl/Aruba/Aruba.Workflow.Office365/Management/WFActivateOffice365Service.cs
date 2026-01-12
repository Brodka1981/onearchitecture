using Aruba.Business.DTO.Office365;
using Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Office365.Management.Operations;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.Office365.Management
{
    public class WFActivateOffice365Service : WorkflowBase<Office365Service, ActivateOffice365ServiceResult, NullWorkflowOperationValidator<Office365Service>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFActivateOffice365Service(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPActivateOffice365Service(this.Parameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
