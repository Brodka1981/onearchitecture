using Aruba.MessageBrokerSystem.Entities;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator
{
    public class WFInviaEsitoRichiesteCommContractsSAP : WorkflowBase<DTO.WFInviaEsitoRichiesteCommContractsSAP_Request, ReadModel.WFInviaEsitoRichiesteCommContractsSAP_Response, NullWorkflowOperationValidator<DTO.WFInviaEsitoRichiesteCommContractsSAP_Request>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public WFInviaEsitoRichiesteCommContractsSAP(MessageBrokerRequest message) : base(message)
        {
        }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();
            steps.Add(new OPInviaEsitoRichiesteCommContractsSAP(Parameter));

            return steps;
        }
        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
        }
    }
}
