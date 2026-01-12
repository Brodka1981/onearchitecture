using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.ArubaWF.WFServiceContract
{
    public class WFPostServiceContractNoteAdmin : WorkflowBase<DTO.ServiceContractNote, bool, NullWorkflowOperationValidator<DTO.ServiceContractNote>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public WFPostServiceContractNoteAdmin(MessageBrokerRequest message)
            : base(message)
        {
        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            steps.Add(new OPPostServiceContractNoteAdmin(operationPar));

            return steps;
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
