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
    public class OPFiberServiceVoiceForceManualActivation : OperationBase<DTO.FiberServiceVoiceForceManualActivationRequest, ReadModel.FiberServiceVoiceForceManualActivationResponse, NullWorkflowOperationValidator<DTO.FiberServiceVoiceForceManualActivationRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ModelInterface deliveryModelInterface;
        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private readonly FiberVoiceProvisioningHelper fiberVoiceProvisioningHelper;

        public OPFiberServiceVoiceForceManualActivation(DTO.FiberServiceVoiceForceManualActivationRequest parameter) : base(parameter)
        {
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            fiberVoiceProvisioningHelper = new FiberVoiceProvisioningHelper(deliveryModelInterface, deliveryReadModelInterface);
        }

        public override void Run()
        {
            Result = new ReadModel.FiberServiceVoiceForceManualActivationResponse();

            try
            {
                // var processingDateUtc = DateTime.UtcNow;
                // var fiberServiceVoice = deliveryReadModelInterface.GetFiberServiceVoice(Parameter.ServiceId);
                // var fiberServiceVoiceAdditionalService = deliveryReadModelInterface.GetFiberServiceAdditionalServices(Parameter.ServiceId)
                //     .First(v => v.AdditionalServiceId == fiberServiceVoice.VoiceAdditionalServiceId);

                deliveryModelInterface.BeginTransaction();

                deliveryModelInterface.SetFiberServiceVoiceProvisioningStatus(Parameter.ServiceId,
                    DTO.Enums.FiberServiceVoiceProvisioningStatus.ManualActivation,
                    DTO.Enums.ServiceStatus.ToBeActivated);

                // fiberVoiceProvisioningHelper.AddOperation(ParentWorkflow, fiberServiceVoiceAdditionalService.PendingWorkOrderId.Value,
                //     $"Attivazione manuale forzata da {Parameter.OperatorName}", true,
                //     DTO.Enums.FiberServiceEventType.VoiceActivationForced);
                
                deliveryModelInterface.InsertServiceNote(Parameter.ServiceId, "Modalità di attivazione della linea voce forzata ad 'Attivazione manuale'", Parameter.OperatorName);

                deliveryModelInterface.CommitTransaction();
            }
            catch (Exception ex)
            {
                deliveryModelInterface.RollbackTransaction();
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_VOICE_FORCE_MANUAL_ACTIVATION, ex);
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
