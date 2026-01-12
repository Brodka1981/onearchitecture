using Aruba.Interfaces.Connectivity.MessageNet;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.Provisioning.Fiber.Voice.Common;
using System;
using System.Linq;
using Aruba.Business.ReadModel.CONNECTIVITY.MessageNet;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPUpdateFiberServiceVoiceProvisioning : OperationBase<DTO.UpdateFiberServiceVoiceProvisioningRequest, ReadModel.UpdateFiberServiceVoiceProvisioningResult, NullWorkflowOperationValidator<DTO.UpdateFiberServiceVoiceProvisioningRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private readonly DELIVERY_ModelInterface deliveryModelInterface;
        private readonly FiberVoiceProvisioningHelper fiberVoiceProvisioningHelper;

        public OPUpdateFiberServiceVoiceProvisioning(DTO.UpdateFiberServiceVoiceProvisioningRequest parameter) : base(parameter)
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            fiberVoiceProvisioningHelper = new FiberVoiceProvisioningHelper(deliveryModelInterface, deliveryReadModelInterface);
        }

        public override void Run()
        {
            var processingDateUtc = DateTime.UtcNow;

            Result = new ReadModel.UpdateFiberServiceVoiceProvisioningResult();

            var newClientId = Parameter.ClientID?.Trim() ?? string.Empty;
            var newUri = Parameter.Uri?.Trim() ?? string.Empty;
            
            MNUserInfoResult messageNetUserInfo = null;

            if (!string.IsNullOrEmpty(newClientId))
            {
                try
                {
                    var messageNetServiceProvider = MessageNetServiceProviderFactory.GetProvider();
                    var result = messageNetServiceProvider.GetUserInfo(newClientId);

                    if (result == null || !result.IsSuccess)
                        throw new Exception();

                    messageNetUserInfo = result.ResponseContent;
                    
                    if (messageNetUserInfo == null)
                        throw new Exception();
                }
                catch (Exception ex)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_CLIENTIDNOTVALID, ex.ToString(), null);
                }
            }
            else if (!string.IsNullOrEmpty(newUri)) // Uri without ClientId
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_CLIENTIDNOTVALID);
            }
            
            if (!string.IsNullOrEmpty(newUri))
            {
                try
                {
                    var messageNetUriInfo = messageNetUserInfo?.Uris?.FirstOrDefault(x => x.Uri == newUri);
                    if (messageNetUriInfo == null)
                        throw new Exception();
                }
                catch (Exception ex)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_URINOTVALID, ex.ToString(), null);
                }
            }
            
            try
            {
                var voiceService = deliveryReadModelInterface.GetFiberServiceVoice(Parameter.ServiceID);
                var voiceAdditionalService = deliveryReadModelInterface.GetFiberServiceAdditionalServices(Parameter.ServiceID)
                    .First(x => x.AdditionalServiceId == voiceService.VoiceAdditionalServiceId);

                var newProvisioningStatus = Parameter.ProvisioningStatus.Value;
                var newPhoneNumber = Parameter.PhoneNumber?.Trim() ?? string.Empty;

                if (!Parameter.IsNumberPortability
                    || (newProvisioningStatus != DTO.Enums.FiberServiceVoiceProvisioningStatus.Waiting
                        && newProvisioningStatus != DTO.Enums.FiberServiceVoiceProvisioningStatus.ActivationError
                        && newProvisioningStatus != DTO.Enums.FiberServiceVoiceProvisioningStatus.ManualActivation))
                {
                    newPhoneNumber = voiceService.PhoneNumber;
                }

                Result = deliveryReadModelInterface.UpdateFiberServiceVoiceProvisioning(Parameter.ServiceID, Parameter.MigrationCode,
                    Parameter.Status.Value, newClientId, newPhoneNumber, newUri, Parameter.IsNumberPortability);

                deliveryModelInterface.SetFiberServiceVoiceProvisioningStatus(Parameter.ServiceID, Parameter.ProvisioningStatus.Value);

                if (Parameter.Status == DTO.Enums.ServiceStatus.Active
                    && Parameter.ProvisioningStatus == DTO.Enums.FiberServiceVoiceProvisioningStatus.ManualActivation
                    && voiceService.VoiceServiceStatus != ReadModel.Enums.ServiceStatuses.Active)
                {
                    fiberVoiceProvisioningHelper.AddOperation(ParentWorkflow, voiceAdditionalService.PendingWorkOrderId.Value,
                        $"Voice activated manually by {Parameter.OperatorName}", true,
                        DTO.Enums.FiberServiceEventType.VoiceActivated);

                    deliveryModelInterface.UpdateFiberServiceWorkOrder(voiceAdditionalService.PendingWorkOrderId.Value,
                        DTO.Enums.FiberServiceWorkOrderStatus.VoiceActivationCompleted,
                        processingDateUtc, processingDateUtc, processingDateUtc);

                    deliveryModelInterface.SetFiberServiceWorkOrderFinalized(voiceAdditionalService.PendingWorkOrderId.Value, true);
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_UPDATEFIBERSERVICEVOICEPROVISIONING.AddPar("Fibra Voice"), ex.ToString(), null);
            }
        }

        public override void Reverse()
        {

        }
    }
}
