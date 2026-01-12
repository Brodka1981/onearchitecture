using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Cloud
{
    public class WFActivateFlexibleContracts : 
        WorkflowBase<DTO.ActivateFlexibleContracts, RM.ActivateFlexibleContractsResult,
            NullWorkflowOperationValidator<DTO.ActivateFlexibleContracts>>
    {
        public override bool CanReverse => false;
        public override bool CanRetry => true;

        public WFActivateFlexibleContracts(MessageBrokerRequest message) 
            : base(message)
        { }
        
        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>
            {
                new OPActivateFlexibleContracts(Parameter)
            };
            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            
        }

    }
}
