using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Voice.Common;
using System;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPFiberServiceVoiceForceActivation : OperationBase<DTO.FiberServiceVoiceForceActivationRequest, ReadModel.FiberServiceVoiceForceActivationResponse, NullWorkflowOperationValidator<DTO.FiberServiceVoiceForceActivationRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ModelInterface deliveryModelInterface;
        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private readonly FiberVoiceProvisioningHelper fiberVoiceProvisioningHelper;

        public OPFiberServiceVoiceForceActivation(DTO.FiberServiceVoiceForceActivationRequest parameter) : base(parameter)
        {
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            fiberVoiceProvisioningHelper = new FiberVoiceProvisioningHelper(deliveryModelInterface, deliveryReadModelInterface);
        }

        public override void Run()
        {
            Result = new ReadModel.FiberServiceVoiceForceActivationResponse();

            try
            {
                // var fiberServiceVoice = deliveryReadModelInterface.GetFiberServiceVoice(Parameter.ServiceId);
                // var fiberServiceVoiceAdditionalService = deliveryReadModelInterface.GetFiberServiceAdditionalServices(Parameter.ServiceId)
                //     .First(v => v.AdditionalServiceId == fiberServiceVoice.VoiceAdditionalServiceId);

                deliveryModelInterface.BeginTransaction();

                deliveryModelInterface.SetFiberServiceVoiceProvisioningStatus(Parameter.ServiceId,
                         DTO.Enums.FiberServiceVoiceProvisioningStatus.ActivationSuccess,
                         DTO.Enums.ServiceStatus.Active);

                // fiberVoiceProvisioningHelper.AddOperation(ParentWorkflow, fiberServiceVoiceAdditionalService.PendingWorkOrderId.Value,
                //        $"Attivazione forzata da {Parameter.OperatorName}", true,
                //        DTO.Enums.FiberServiceEventType.VoiceActivationForced);

                deliveryModelInterface.InsertServiceNote(Parameter.ServiceId, "Stato della linea voce forzato in 'Attiva'", Parameter.OperatorName);
                
                // Provisioning Scheduler will take care of WO finalization, Customer notification and AdditionalService finalization
                deliveryModelInterface.CommitTransaction();
            }
            catch (Exception ex)
            {
                deliveryModelInterface.RollbackTransaction();
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_VOICE_FORCE_ACTIVATION, ex);
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
