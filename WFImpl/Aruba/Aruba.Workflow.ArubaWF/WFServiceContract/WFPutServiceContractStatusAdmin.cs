using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.ArubaWF.WFServiceContract
{
    public class WFPutServiceContractStatusAdmin : WorkflowBase<DTO.ServiceContractStatus, bool, NullWorkflowOperationValidator<DTO.ServiceContractStatus>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFPutServiceContractStatusAdmin(MessageBrokerRequest message)
            : base(message)
        {
        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPPutServiceContractStatusAdmin(operationPar));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
