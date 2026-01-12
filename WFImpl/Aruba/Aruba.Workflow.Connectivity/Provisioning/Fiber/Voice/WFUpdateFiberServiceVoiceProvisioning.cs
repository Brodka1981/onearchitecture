using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.ObjectModel;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class WFUpdateFiberServiceVoiceProvisioning : WorkflowBase<DTO.UpdateFiberServiceVoiceProvisioningRequest, ReadModel.UpdateFiberServiceVoiceProvisioningResult, NullWorkflowOperationValidator<DTO.UpdateFiberServiceVoiceProvisioningRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public WFUpdateFiberServiceVoiceProvisioning(MessageBrokerRequest message) : base(message) { }

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            return new ObservableCollection<IOperationBase>
            {
                new OPUpdateFiberServiceVoiceProvisioning(Parameter)
            };
        }
        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {

        }
    }
}
