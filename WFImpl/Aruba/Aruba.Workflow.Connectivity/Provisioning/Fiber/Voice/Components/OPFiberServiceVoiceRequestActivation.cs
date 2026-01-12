using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.Voice.Components
{
    public class OPFiberServiceVoiceRequestActivation : OperationBase<DTO.FiberServiceVoiceRequestActivationRequest,
        ReadModel.FiberServiceVoiceRequestActivationResponse,
        NullWorkflowOperationValidator<DTO.FiberServiceVoiceRequestActivationRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ModelInterface deliveryModelInterface;
        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;

        private DateTime processingDateUtc;
        private ReadModel.FiberService fiberService;

        public OPFiberServiceVoiceRequestActivation(DTO.FiberServiceVoiceRequestActivationRequest parameter) : base(parameter)
        {
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
        }

        public override void Run()
        {
            Result = new ReadModel.FiberServiceVoiceRequestActivationResponse();

            processingDateUtc = DateTime.UtcNow;
            fiberService = deliveryReadModelInterface.GetFiberService(Parameter.ServiceId);

            deliveryModelInterface.BeginTransaction();

            try
            {
                deliveryModelInterface.SetFiberServiceAdditionalServiceActivation(fiberService.VoiceAdditionalServiceId.Value, DTO.Enums.ServiceStatus.UserCreation, null);
                deliveryModelInterface.SetFiberServiceVoiceProvisioningStatus(fiberService.ServiceID, DTO.Enums.FiberServiceVoiceProvisioningStatus.Waiting);

                SendOperatorNotification(DTO.Enums.FiberServiceEventType.VoiceActivationRequested);

                deliveryModelInterface.CommitTransaction();
            }
            catch (WorkflowOperationException ex)
            {
                deliveryModelInterface.RollbackTransaction();
                throw;
            }
            catch (Exception ex)
            {
                deliveryModelInterface.RollbackTransaction();
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_VOICE_REQUESTACTIVATION.AddPar("Fonia"), ex);
            }

            Result.IsSuccess = true;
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
