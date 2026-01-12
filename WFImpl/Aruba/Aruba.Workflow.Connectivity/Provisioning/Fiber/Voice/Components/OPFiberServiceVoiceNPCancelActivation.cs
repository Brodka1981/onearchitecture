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
    public class OPFiberServiceVoiceNPCancelActivation : OperationBase<DTO.FiberServiceVoiceNPCancelActivationRequest, ReadModel.FiberServiceVoiceNPCancelActivationResponse, NullWorkflowOperationValidator<DTO.FiberServiceVoiceNPCancelActivationRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ModelInterface deliveryModelInterface;
        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private readonly FiberVoiceProvisioningHelper fiberVoiceProvisioningHelper;

        public OPFiberServiceVoiceNPCancelActivation(DTO.FiberServiceVoiceNPCancelActivationRequest parameter) : base(parameter)
        {
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            fiberVoiceProvisioningHelper = new FiberVoiceProvisioningHelper(deliveryModelInterface, deliveryReadModelInterface);
        }

        public override void Run()
        {
            Result = new ReadModel.FiberServiceVoiceNPCancelActivationResponse();

            try
            {
                var processingDateUtc = DateTime.UtcNow;
                var fiberServiceVoice = deliveryReadModelInterface.GetFiberServiceVoice(Parameter.ServiceId);
                var fiberServiceVoiceAdditionalService = deliveryReadModelInterface.GetFiberServiceAdditionalServices(Parameter.ServiceId)
                    .First(v => v.AdditionalServiceId == fiberServiceVoice.VoiceAdditionalServiceId);

                deliveryModelInterface.BeginTransaction();

                deliveryModelInterface.SetFiberServiceVoiceProvisioningStatus(Parameter.ServiceId,
                    DTO.Enums.FiberServiceVoiceProvisioningStatus.ActivationCanceled,
                    DTO.Enums.ServiceStatus.ActivationCanceled);

                deliveryModelInterface.SetFiberServiceAdditionalServiceActivation(fiberServiceVoice.VoiceAdditionalServiceId,
                    DTO.Enums.ServiceStatus.ActivationCanceled, processingDateUtc, null);

                fiberVoiceProvisioningHelper.AddOperation(ParentWorkflow, fiberServiceVoiceAdditionalService.PendingWorkOrderId.Value,
                    $"Attivazione annullata da {Parameter.OperatorName}", true,
                    DTO.Enums.FiberServiceEventType.VoiceActivationCancelled);

                deliveryModelInterface.UpdateFiberServiceWorkOrder(fiberServiceVoiceAdditionalService.PendingWorkOrderId.Value,
                    DTO.Enums.FiberServiceWorkOrderStatus.VoiceActivationFailed,
                    DateTime.UtcNow, DateTime.UtcNow);

                deliveryModelInterface.SetFiberServiceWorkOrderFinalized(fiberServiceVoiceAdditionalService.PendingWorkOrderId.Value, true);

                deliveryModelInterface.CommitTransaction();
            }
            catch (Exception ex)
            {
                deliveryModelInterface.RollbackTransaction();
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_VOICE_CANCEL_ACTIVATION, ex);
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
