using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;


namespace Aruba.Workflow.Cloud
{
    public class WFAddCloudUser : WorkflowBase<DTO.AddCloudUserRequest, RM.AddCloudUserResult, NullWorkflowOperationValidator<DTO.AddCloudUserRequest>>
    {
        public WFAddCloudUser(MessageBrokerRequest message) : base(message)
        { }

        public override bool CanReverse => false;
        public override bool CanRetry => false;

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();                        
            steps.Add(new OPAddCloudUser(this.Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
