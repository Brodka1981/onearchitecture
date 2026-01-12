using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Cloud
{
    public class WFChangeCloudOwnership : WorkflowBase<DTO.ChangeCloudOwnershipRequest, RM.ChangeCloudOwnershipResult, NullWorkflowOperationValidator<DTO.ChangeCloudOwnershipRequest>>
    {
        public WFChangeCloudOwnership(MessageBrokerRequest message) : base(message)
        { }

        public override bool CanReverse => false;
        public override bool CanRetry => false;

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();                        
            steps.Add(new OPChangeCloudOwnership(this.Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
