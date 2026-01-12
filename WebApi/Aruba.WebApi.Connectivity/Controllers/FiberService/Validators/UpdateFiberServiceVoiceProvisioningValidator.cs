using Aruba.Interfaces.Common;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers.FiberService.Validators
{
    public class UpdateFiberServiceVoiceProvisioningValidator : ApiControllerValidatorBase<DTO.UpdateFiberServiceVoiceProvisioningRequest>
    {
        private static readonly DTO.Enums.ServiceStatus[] AllowedStatus = new DTO.Enums.ServiceStatus[]
        {
            DTO.Enums.ServiceStatus.WaitingForDocuments,
            DTO.Enums.ServiceStatus.ToBeActivated,
            DTO.Enums.ServiceStatus.Activating,
            DTO.Enums.ServiceStatus.Active,
            DTO.Enums.ServiceStatus.ActivatingError
        };

        private static readonly DTO.Enums.FiberServiceVoiceProvisioningStatus[] AllowedProvisioningStatus = new DTO.Enums.FiberServiceVoiceProvisioningStatus[]
        {
            DTO.Enums.FiberServiceVoiceProvisioningStatus.ActivationSuccess,
            DTO.Enums.FiberServiceVoiceProvisioningStatus.ActivationError,
            DTO.Enums.FiberServiceVoiceProvisioningStatus.ManualActivation
        };

        public UpdateFiberServiceVoiceProvisioningValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.UpdateFiberServiceVoiceProvisioningRequest request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_INVALIDREQUEST);
            }

            if (request.ServiceID < 1)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTSPECIFIED);
            }

            var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(Controller.UserContext);

            var service = deliveryReadModelInterface.GetFiberService(request.ServiceID);
            if (service == null || Controller.IsCustomer && Controller.UserContext.UserName != service.Login)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTEXIST);
            }

            if (Controller.UserContext.SubjectType == SubjectType.Customer)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_FIBEROPERATION_ISUSERNOTAUTHORIZED);
            }

            if (string.IsNullOrEmpty(request.ClientID))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_CLIENTIDNOTSPECIFIED);
            }

            var voiceService = deliveryReadModelInterface.GetFiberServiceVoice(request.ServiceID);
            if (voiceService == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_VOICENOTFOUND);
            }

            if (!request.Status.HasValue && !request.ProvisioningStatus.HasValue)
            {
                request.Status = (DTO.Enums.ServiceStatus)voiceService.VoiceServiceStatus;
                request.ProvisioningStatus = (DTO.Enums.FiberServiceVoiceProvisioningStatus)voiceService.ProvisioningStatus;
            }
            else if (!request.Status.HasValue || !request.ProvisioningStatus.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_STATUSNOTSPECIFIED);
            }
            else
            {
                if (!Enum.IsDefined(typeof(DTO.Enums.ServiceStatus), request.Status) || !Enum.IsDefined(typeof(DTO.Enums.FiberServiceVoiceProvisioningStatus), request.ProvisioningStatus))
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_STATUSNOTSPECIFIED);
                }

                if (!AllowedStatus.Contains(request.Status.Value) || !AllowedProvisioningStatus.Contains(request.ProvisioningStatus.Value))
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_STATUSNOTVALID);
                }

                if (request.Status == DTO.Enums.ServiceStatus.WaitingForDocuments && request.ProvisioningStatus != DTO.Enums.FiberServiceVoiceProvisioningStatus.ManualActivation)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_STATUSNOTVALID);
                }

                if (request.Status == DTO.Enums.ServiceStatus.Active && request.ProvisioningStatus != DTO.Enums.FiberServiceVoiceProvisioningStatus.ActivationSuccess)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_STATUSNOTVALID);
                }

                if (request.Status != DTO.Enums.ServiceStatus.Active && request.ProvisioningStatus == DTO.Enums.FiberServiceVoiceProvisioningStatus.ActivationSuccess)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_STATUSNOTVALID);
                }
            }
        }
    }
}