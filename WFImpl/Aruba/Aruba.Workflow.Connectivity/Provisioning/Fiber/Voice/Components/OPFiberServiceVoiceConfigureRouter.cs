using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Voice.Common;
using System;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPFiberServiceVoiceConfigureRouter : OperationBase<DTO.FiberServiceVoiceConfigureRouterRequest, ReadModel.FiberServiceVoiceConfigureRouterResult, NullWorkflowOperationValidator<DTO.FiberServiceVoiceConfigureRouterRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private readonly DELIVERY_ModelInterface deliveryModelInterface;
        private readonly FiberVoiceProvisioningHelper fiberVoiceProvisioningHelper;
        private IntegrationHelper integrationHelper;

        public OPFiberServiceVoiceConfigureRouter(DTO.FiberServiceVoiceConfigureRouterRequest parameter) : base(parameter)
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            fiberVoiceProvisioningHelper = new FiberVoiceProvisioningHelper(deliveryModelInterface, deliveryReadModelInterface);
        }

        public override void Run()
        {
            var fiberService = deliveryReadModelInterface.GetFiberService(Parameter.ServiceID);
            var voiceServiceSummary = deliveryReadModelInterface.GetFiberServiceVoiceSummary(Parameter.ServiceID);
            var voice = deliveryReadModelInterface.GetFiberServiceVoice(Parameter.ServiceID);

            var workOrderId = fiberVoiceProvisioningHelper.GetOrCreateVoiceWorkOrder(new DTO.FiberServiceWorkOrder
            {
                Type = DTO.Enums.FiberServiceWorkOrderType.VoiceActivation,
                FiberServiceId = fiberService.ServiceID,
                OrderId = null,
                OrderCodeOLO = $"Voice_{fiberService.VoiceAdditionalServiceId}A",
                StartDateUtc = DateTime.UtcNow,
                Status = DTO.Enums.FiberServiceWorkOrderStatus.VoiceActivationStarted
            });

            integrationHelper = new IntegrationHelper(deliveryModelInterface, deliveryReadModelInterface, workOrderId, ParentWorkflow);

            try
            {
                integrationHelper.AcsCreateConfiguration(fiberService.OFServiceId, voiceServiceSummary.VoiceService.PhoneNumber, voiceServiceSummary.VoiceService.Uri, voice.MessageNetUserId);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICEVOICE_CALL_ACS_SERVICE, ex.ToString(), null);
            }
        }

        public override void Reverse()
        {

        }
    }
}