using Aruba.Interfaces.ReadModel;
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
        [HttpPost]
        public ApiResponse<ReadModel.FiberStaticIpRequestResult> RequestStaticIpv4Activation([FromBody] DTO.FiberStaticIpv4ActivationRequest request)
        {
            return ExecuteWorkflow<DTO.FiberStaticIpv4ActivationRequest, ReadModel.FiberStaticIpRequestResult>(request, new RequestStaticIpv4ActivationValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModel.FiberStaticIpRequestResult> RequestStaticIpv4Deactivation([FromBody] DTO.FiberStaticIpv4DeactivationRequest request)
        {
            return ExecuteWorkflow<DTO.FiberStaticIpv4DeactivationRequest, ReadModel.FiberStaticIpRequestResult>(request, new RequestStaticIpv4DeactivationValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModel.FiberStaticIpRequestResult> RequestStaticIpv6Activation([FromBody] DTO.FiberStaticIpv6ActivationRequest request)
        {
            return ExecuteWorkflow<DTO.FiberStaticIpv6ActivationRequest, ReadModel.FiberStaticIpRequestResult>(request, new RequestStaticIpv6ActivationValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModel.FiberStaticIpRequestResult> RequestStaticIpv6Deactivation([FromBody] DTO.FiberStaticIpv6DeactivationRequest request)
        {
            return ExecuteWorkflow<DTO.FiberStaticIpv6DeactivationRequest, ReadModel.FiberStaticIpRequestResult>(request, new RequestStaticIpv6DeactivationValidator(this));
        }

        public ApiResponse<ReadModel.FiberServiceIpProvisioningState> GetIpProvisioningState(int serviceId)
        {
            var response = new ApiResponse<ReadModel.FiberServiceIpProvisioningState>();

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                response.Body = deliveryReadModelInterface.GetFiberServiceIpProvisioningState(serviceId);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_GETIPPROVISIONINGSTATE_OPERATIONFAILURE);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        [HttpPost]
        public ApiResponse<ReadModel.ChangeFiberCgnatModeResult> ChangeCgnatMode([FromBody] DTO.ChangeFiberCgnatModeRequest request)
        {
            return ExecuteWorkflow<DTO.ChangeFiberCgnatModeRequest, ReadModel.ChangeFiberCgnatModeResult>(request, new ChangeCgnatModeValidator(this));
        }
    }
}