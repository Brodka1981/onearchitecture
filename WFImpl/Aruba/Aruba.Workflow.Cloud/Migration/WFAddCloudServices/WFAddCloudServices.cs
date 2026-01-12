using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Cloud
{
    public class WFAddCloudServices : WorkflowBase<DTO.AddCloudServicesRequest, object, NullWorkflowOperationValidator<DTO.AddCloudServicesRequest>>
    {
        public WFAddCloudServices(MessageBrokerRequest message) : base(message)
        { }

        public override bool CanReverse => false;
        public override bool CanRetry => false;

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();                        
            steps.Add(new OPAddCloudServices(this.Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
