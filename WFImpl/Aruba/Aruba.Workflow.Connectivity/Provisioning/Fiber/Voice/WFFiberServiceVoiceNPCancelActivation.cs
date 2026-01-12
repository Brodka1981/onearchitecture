using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{ 
    public class WFFiberServiceVoiceNPCancelActivation : WorkflowBase<DTO.FiberServiceVoiceNPCancelActivationRequest, ReadModel.FiberServiceVoiceNPCancelActivationResponse, NullWorkflowOperationValidator<DTO.FiberServiceVoiceNPCancelActivationRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFFiberServiceVoiceNPCancelActivation(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>
            {
                new OPFiberServiceVoiceNPCancelActivation(Parameter)
            };
        }

        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}
