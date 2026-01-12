using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;

namespace Aruba.Workflow.Office365.Management
{
    public class WFCreateOffice365 : WorkflowBase<CreateOffice365Service, CreateOffice365Result, WFCreateOffice365Validator>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public WFCreateOffice365(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            
            steps.Add(new OPCreateOffice365Service(this.Parameter));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        { }

        public override CreateOffice365Result GetResult()
        {
            return new CreateOffice365Result() { };
        }
    }
}
