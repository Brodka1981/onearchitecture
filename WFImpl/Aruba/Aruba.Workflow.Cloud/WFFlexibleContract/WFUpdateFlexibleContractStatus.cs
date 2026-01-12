using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Cloud
{
    public class WFUpdateFlexibleContractStatus : 
        WorkflowBase<DTO.UpdateFlexibleContractStatus, RM.UpdateFlexibleContractStatusResult, NullWorkflowOperationValidator<DTO.UpdateFlexibleContractStatus>>
    {
        public WFUpdateFlexibleContractStatus(MessageBrokerRequest message) : base(message) { }

        public override bool CanReverse => false;
        public override bool CanRetry => true;

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>
            {
                new OPUpdateFlexibleContractStatus(Parameter)
            };
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}
