using Aruba.Interfaces.Common;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Cloud.Controllers.PleskLicense.Validators;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Linq;
using System.Web.Http;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Cloud.Controllers.PleskLicense
{
    public class PleskLicenseController : ApiControllerBase
    {
        public ApiResponse<PaginatedResult<RM.GetPleskTuxCareQueuesToProcessResult>> GetPleskTuxCareQueuesToProcess(int dataCenterId, int pageNum, int pageSize)
        {
            return ExecuteAndCatch(() =>
            {
                if (pageNum <= 0 || pageSize <= 0)
                    throw new WorkflowOperationException(MessageCodesCloud.VLD_PLESKTUXCARE_INVALID_REQUEST.AddPar("Invalid paging"));

                if (dataCenterId <= 0)
                    throw new WorkflowOperationException(MessageCodesCloud.VLD_PLESKTUXCARE_INVALID_REQUEST.AddPar("Invalid DataCenterId"));

                var readModelInterface = new TECHNO_CLOUD_ReadModelInterface(UserContext);
                var getPleskTuxCareQueuesResult = readModelInterface.GetPleskTuxCareQueuesToProcess(dataCenterId, pageNum, pageSize);
                return new ApiResponse<PaginatedResult<RM.GetPleskTuxCareQueuesToProcessResult>>
                {
                    Success = true,
                    Body = new PaginatedResult<RM.GetPleskTuxCareQueuesToProcessResult>
                    {
                        PageNum = getPleskTuxCareQueuesResult.PageNum,
                        TotalItems = getPleskTuxCareQueuesResult.TotalItems,
                        Items = getPleskTuxCareQueuesResult.Items.Select(x => new RM.GetPleskTuxCareQueuesToProcessResult(x)).ToList()
                    }
                };
            });
        }

        [HttpPut]
        public ApiResponse PutPleskTuxCareQueue(DTO.PutPleskTuxCareQueueRequest request)
        {
            return ExecuteWorkflow<DTO.PutPleskTuxCareQueueRequest, object>(request,
                 new PutPleskTuxCareQueueRequestValidator(this));
        }

        #region ExecuteAndCatch

        protected ApiResponse ExecuteAndCatch(Action action)
        {
            var result = new ApiResponse();

            try
            {
                action.Invoke();
                result.Success = true;
            }
            catch (WorkflowOperationException ex)
            {
                result.SetMessageCode(ex.MessageCode);
                result.ExceptionMessage = ex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                result.SetMessageCode(MessageCodesCloud.ERR_PLESKTUXCARE_GENERIC_ERROR);
                result.ExceptionMessage = ex.ToStringEx();
            }

            return result;
        }

        protected ApiResponse<TOut> ExecuteAndCatch<TOut>(Func<ApiResponse<TOut>> function)
        {
            var result = new ApiResponse<TOut>();

            try
            {
                var response = function.Invoke();

                result = new ApiResponse<TOut>(response);

                if (response.Success && response.Body != null)
                {
                    result.Body = response.Body;
                }

            }
            catch (WorkflowOperationException ex)
            {
                result.SetMessageCode(ex.MessageCode);
                result.ExceptionMessage = ex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                result.SetMessageCode(MessageCodesCloud.ERR_PLESKTUXCARE_GENERIC_ERROR);
                result.ExceptionMessage = ex.ToStringEx();
            }

            return result;
        }

        #endregion
    }
}