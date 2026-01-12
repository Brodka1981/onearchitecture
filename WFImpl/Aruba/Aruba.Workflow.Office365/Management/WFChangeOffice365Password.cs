using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.Office365.Management
{
    public class WFChangeOffice365Password : WorkflowBase<ChangeOffice365Password, ChangeOffice365PasswordResult, NullWorkflowOperationValidator<ChangeOffice365Password>>
    {
        public override bool CanRetry { get { return false; } }
        public override bool CanReverse { get { return false; } }

        public WFChangeOffice365Password(MessageBrokerRequest message) : base(message)
        {
        }
        
        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            steps.Add(new OPChangeOffice365Password(this.Parameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
