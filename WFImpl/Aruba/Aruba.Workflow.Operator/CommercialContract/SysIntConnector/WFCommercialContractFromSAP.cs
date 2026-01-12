using System.Collections.ObjectModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator
{
   public class WFCommercialContractFromSAP : WorkflowBase<DTO.CommercialContractFromSAP_Request, ReadModel.CommercialContractFromSAP, NullWorkflowOperationValidator<DTO.CommercialContractFromSAP_Request>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFCommercialContractFromSAP(MessageBrokerRequest message) : base(message) { }
        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPCommercialContractFromSAP(operationPar));

           
            return steps;
        }
        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }

        
    }
}
