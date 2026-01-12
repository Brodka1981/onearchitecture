using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Connectivity.Controllers.FiberService.Validators;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Web.Http;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers.FiberService
{
    public partial class FiberServiceController
    {
        public ApiResponse<ReadModel.FiberServiceVoiceSummaryResponse> GetFiberServiceVoiceSummary(int serviceId)
        {
            var response = new ApiResponse<ReadModel.FiberServiceVoiceSummaryResponse>();

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                var fiberService = deliveryReadModelInterface.GetFiberService(serviceId);
                if (fiberService == null)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTEXIST);
                }

                if (IsCustomer && UserContext.UserName != fiberService.Login)
                {
                    response.Body = null;
                    response.Success = false;
                    return response;
                }

                response.Body = deliveryReadModelInterface.GetFiberServiceVoiceSummary(serviceId);
                response.Success = true;
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_SERVICES_GETFIBERSERVICEVOICESUMMARY);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.FiberServiceVoiceCallHistoryResponse> GetFiberServiceVoiceCallHistory(int serviceId, VoicePeriodType period, int pageNumber = 0, int pageSize = 10, string sortBy = null, bool sortAsc = false)
        {
            var response = new ApiResponse<ReadModel.FiberServiceVoiceCallHistoryResponse>();

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                var fiberService = deliveryReadModelInterface.GetFiberService(serviceId);
                if (fiberService == null)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_FIBEROPERATION_SERVICENOTEXIST);
                }

                if (IsCustomer && UserContext.UserName != fiberService.Login)
                {
                    response.Body = null;
                    response.Success = false;
                    return response;
                }

                response.Body = deliveryReadModelInterface.GetFiberServiceVoiceCallHistory(serviceId, period, pageNumber, pageSize, sortBy, sortAsc);
                response.Success = true;
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_SERVICES_GETVOICE);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        [HttpPost]
        public ApiResponse<ReadModel.FiberServiceVoiceRechargeResponse> FiberServiceVoiceCreateRechargeOrder([FromBody] DTO.FiberServiceVoiceRechargeRequest request)
        {
            return ExecuteWorkflow<DTO.FiberServiceVoiceRechargeRequest, ReadModel.FiberServiceVoiceRechargeResponse>(request, new FiberServiceVoiceRechargeValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModel.UpdateFiberServiceVoiceProvisioningResult> UpdateFiberServiceVoiceProvisioning([FromBody] DTO.UpdateFiberServiceVoiceProvisioningRequest request)
        {
            return ExecuteWorkflow<DTO.UpdateFiberServiceVoiceProvisioningRequest, ReadModel.UpdateFiberServiceVoiceProvisioningResult>(request, new UpdateFiberServiceVoiceProvisioningValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModel.FiberServiceVoiceStartActivationResponse> FiberServiceVoiceStartActivation([FromBody] DTO.FiberServiceVoiceStartActivationRequest request)
        {
            return ExecuteWorkflow<DTO.FiberServiceVoiceStartActivationRequest, ReadModel.FiberServiceVoiceStartActivationResponse>(request, new FiberServiceVoiceActivationValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModel.FiberServiceVoiceRequestActivationResponse> FiberServiceVoiceRequestActivation([FromBody] DTO.FiberServiceVoiceRequestActivationRequest activationRequest)
        {
            return ExecuteWorkflow<DTO.FiberServiceVoiceRequestActivationRequest, ReadModel.FiberServiceVoiceRequestActivationResponse>(activationRequest);
        }

        [HttpPost]
        public ApiResponse<ReadModel.FiberServiceVoiceConfigureRouterResult> FiberServiceVoiceConfigureRouter([FromBody] DTO.FiberServiceVoiceConfigureRouterRequest request)
        {
            return ExecuteWorkflow<DTO.FiberServiceVoiceConfigureRouterRequest, ReadModel.FiberServiceVoiceConfigureRouterResult>(request, new FiberServiceVoiceConfigureRouterValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModel.FiberServiceVoiceAddModulesResponse> FiberServiceVoiceAddModules([FromBody] DTO.FiberServiceVoiceAddModulesRequest request)
        {
            return ExecuteWorkflow<DTO.FiberServiceVoiceAddModulesRequest, ReadModel.FiberServiceVoiceAddModulesResponse>(request, new FiberServiceVoiceAddModulesValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModel.FiberServiceVoiceCreateMNUserResponse> FiberServiceVoiceCreateMNUser([FromBody] DTO.FiberServiceVoiceCreateMNUserRequest request)
        {
            return ExecuteWorkflow<DTO.FiberServiceVoiceCreateMNUserRequest, ReadModel.FiberServiceVoiceCreateMNUserResponse>(request, new FiberServiceVoiceCreateMNUserValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModel.FiberServiceVoiceStartDeactivationResult> FiberServiceVoiceStartDeactivation([FromBody] DTO.FiberServiceVoiceStartDeactivationRequest request)
        {
            return ExecuteWorkflow<DTO.FiberServiceVoiceStartDeactivationRequest, ReadModel.FiberServiceVoiceStartDeactivationResult>(request, new FiberServiceVoiceStartDeactivationValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModel.FiberServiceVoiceCancelActivationResponse> FiberServiceVoiceCancelActivation([FromBody] DTO.FiberServiceVoiceCancelActivationRequest request)
        {
            return ExecuteWorkflow<DTO.FiberServiceVoiceCancelActivationRequest, ReadModel.FiberServiceVoiceCancelActivationResponse>(request, new FiberServiceVoiceCancelActivationValidator(this));
        }

        //[HttpPost]
        //public ApiResponse<ReadModel.FiberServiceVoiceForceActivationResponse> FiberServiceVoiceForceActivation([FromBody] DTO.FiberServiceVoiceForceActivationRequest request)
        //{
        //    return ExecuteWorkflow<DTO.FiberServiceVoiceForceActivationRequest, ReadModel.FiberServiceVoiceForceActivationResponse>(request, new FiberServiceVoiceForceActivationValidator(this));
        //}

        [HttpPost]
        public ApiResponse<ReadModel.FiberServiceVoiceForceNewLineActivationResponse> FiberServiceVoiceForceNewLineActivation([FromBody] DTO.FiberServiceVoiceForceNewLineActivationRequest request)
        {
            return ExecuteWorkflow<DTO.FiberServiceVoiceForceNewLineActivationRequest, ReadModel.FiberServiceVoiceForceNewLineActivationResponse>(request, new FiberServiceVoiceForceNewLineActivationValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModel.FiberServiceVoiceForceManualActivationResponse> FiberServiceVoiceForceManualActivation([FromBody] DTO.FiberServiceVoiceForceManualActivationRequest request)
        {
            return ExecuteWorkflow<DTO.FiberServiceVoiceForceManualActivationRequest, ReadModel.FiberServiceVoiceForceManualActivationResponse>(request, new FiberServiceVoiceForceManualActivationValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModel.FiberServiceVoiceMultiChannelRequestResult> RequestVoiceMultiChannelActivation([FromBody] DTO.FiberServiceVoiceMultiChannelActivationRequest request)
        {
            return ExecuteWorkflow<DTO.FiberServiceVoiceMultiChannelActivationRequest, ReadModel.FiberServiceVoiceMultiChannelRequestResult>(request, new RequestVoiceMultiChannelActivationValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModel.FiberServiceVoiceMultiChannelRequestResult> RequestVoiceMultiChannelDeactivation([FromBody] DTO.FiberServiceVoiceMultiChannelDeactivationRequest request)
        {
            return ExecuteWorkflow<DTO.FiberServiceVoiceMultiChannelDeactivationRequest, ReadModel.FiberServiceVoiceMultiChannelRequestResult>(request, new RequestVoiceMultiChannelDeactivationValidator(this));
        }
    }
}