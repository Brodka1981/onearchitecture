using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Voice.Common;
using System;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPFiberServiceVoiceStartActivation : OperationBase<DTO.FiberServiceVoiceStartActivationRequest, ReadModel.FiberServiceVoiceStartActivationResponse, NullWorkflowOperationValidator<DTO.FiberServiceVoiceStartActivationRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ModelInterface deliveryModelInterface;
        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private readonly FiberVoiceProfileResolver fiberVoiceProfileResolver;
        private readonly FiberVoiceProvisioningHelper fiberVoiceProvisioningHelper;

        private DateTime processingDateUtc;

        private ReadModel.FiberService fiberService;

        public OPFiberServiceVoiceStartActivation(DTO.FiberServiceVoiceStartActivationRequest parameter) : base(parameter)
        {
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            fiberVoiceProfileResolver = new FiberVoiceProfileResolver(deliveryReadModelInterface);
            fiberVoiceProvisioningHelper = new FiberVoiceProvisioningHelper(deliveryModelInterface, deliveryReadModelInterface);
        }

        public override void Run()
        {
            Result = new ReadModel.FiberServiceVoiceStartActivationResponse();
            Result.IsSuccess = false;
            Result.VoiceId = 0;

            processingDateUtc = DateTime.UtcNow;
            fiberService = deliveryReadModelInterface.GetFiberService(Parameter.ServiceId);

            deliveryModelInterface.BeginTransaction();

            try
            {
                Result.VoiceId = CreateVoiceService();
                deliveryModelInterface.CommitTransaction();
            }
            catch (WorkflowOperationException)
            {
                deliveryModelInterface.RollbackTransaction();
                throw;
            }
            catch (Exception ex)
            {
                deliveryModelInterface.RollbackTransaction();
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_VOICE_REQUESTSAVEFAILURE.AddPar("Fonia"), ex);
            }

            try
            {
                var workOrderId = fiberVoiceProvisioningHelper.GetOrCreateVoiceWorkOrder(new DTO.FiberServiceWorkOrder
                {
                    Type = DTO.Enums.FiberServiceWorkOrderType.VoiceActivation,
                    FiberServiceId = fiberService.ServiceID,
                    OrderId = null,
                    OrderCodeOLO = $"Voice_{Result.VoiceId}A",
                    StartDateUtc = processingDateUtc,
                    Status = DTO.Enums.FiberServiceWorkOrderStatus.VoiceActivationStarted
                });

                SendOperatorNotification(DTO.Enums.FiberServiceEventType.VoiceActivationRequested);

                var eventType = Parameter.ActivationType == DTO.Enums.FiberServiceVoiceActivationType.NewActivation
                    ? DTO.Enums.FiberServiceEventType.VoiceActivationRequested
                    : DTO.Enums.FiberServiceEventType.VoiceActivationPortabilityRequested;

                fiberVoiceProvisioningHelper.AddOperation(ParentWorkflow, workOrderId, string.Empty, true, eventType);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_VOICE_FAILURE, ex);
            }

            Result.IsSuccess = true;
        }

        private int CreateVoiceService()
        {
            int voiceProfileId = fiberVoiceProfileResolver.GetDefault().VoiceProfileId;
            int voiceId = deliveryModelInterface.CreateFiberServiceVoice(Parameter.ServiceId, DTO.Enums.ServiceStatus.UserCreation,
                processingDateUtc, Parameter.ActivationType, voiceProfileId,
                Parameter.PhoneNumber, Parameter.MigrationCode, ReadModel.Enums.TypologyRequestedFrom.CustomerArea);

            deliveryModelInterface.SetFiberServiceVoiceAdditionalService(Parameter.ServiceId, voiceId);
            deliveryModelInterface.SetFiberServiceVoiceProvisioningStatus(Parameter.ServiceId, DTO.Enums.FiberServiceVoiceProvisioningStatus.Waiting);

            return voiceId;
        }

        private void SendOperatorNotification(DTO.Enums.FiberServiceEventType eventType)
        {
            ExecuteWorkflowAsync("Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFNotifyFiberVoiceServiceEventToOperator", new DTO.FiberVoiceServiceEventOperatorNotification
            {
                ServiceId = fiberService.ServiceID,
                EventType = eventType,
                EventDate = processingDateUtc
            });
        }

        public override void Reverse()
        {

        }
    }
}
