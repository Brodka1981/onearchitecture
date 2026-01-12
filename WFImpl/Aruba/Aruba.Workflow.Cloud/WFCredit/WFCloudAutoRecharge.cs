using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Cloud
{
    public class WFCloudAutoRecharge : WorkflowBase<DTO.CloudAutoRechargeRequest, ReadModel.CloudAutoRechargeResponse, NullWorkflowOperationValidator<DTO.CloudAutoRechargeRequest>>
    {
        public WFCloudAutoRecharge(MessageBrokerRequest message) : base(message)
        { }

        public override bool CanReverse => false;
        public override bool CanRetry => true;

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();                        
            steps.Add(new OPMakeAutoRecharge(this.Parameter));
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
