using Aruba.Business.DTO;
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
        [HttpGet]
        public ApiResponse<ReadModel.StopGoDetails> GetStopGoSummary(int serviceId, bool getAll = false, bool legacyBehavior = false)
        {
            var response = new ApiResponse<ReadModel.StopGoDetails>();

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

                response.Body = deliveryReadModelInterface.GetStopGoSummary(serviceId, legacyBehavior);
                response.Success = true;
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_SERVICES_GETSTOPGOSUMMARY);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        [HttpGet]
        public ApiResponse<ReadModel.StopGoContabilizzatoDetails> GetStopGoBilled(int serviceId)
        {
            var response = new ApiResponse<ReadModel.StopGoContabilizzatoDetails>();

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

                response.Body = deliveryReadModelInterface.GetStopGoBilled(serviceId);
                response.Success = true;
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_FIBERSERVICE_SERVICES_GETSTOPGOBILLED);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        [HttpPost]
        public ApiResponse<ReadModel.ProgramFiberServiceStopGoResult> ProgramStopGo([FromBody] DTO.FiberServiceStopGoRequest request)
        {
            return ExecuteWorkflow<DTO.FiberServiceStopGoRequest, ReadModel.ProgramFiberServiceStopGoResult>(request, new ProgramStopGoValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModel.DeleteFiberStopGoResult> DeleteStopGo([FromBody] int stopGoId)
        {
            FiberServiceDeleteStopGoRequest request = new FiberServiceDeleteStopGoRequest();
            request.StopGoID = stopGoId;
            return ExecuteWorkflow<DTO.FiberServiceDeleteStopGoRequest, ReadModel.DeleteFiberStopGoResult>(request, new DeleteStopGoValidator(this));
        }
    }
}