using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using ReadModel = Aruba.Business.ReadModel;
using System.Web.Http;
using Aruba.Interfaces.Common;
using DTO = Aruba.Business.DTO;
using Aruba.WebApi.Cloud.Controllers.AdminCloud.Validators;

namespace Aruba.WebApi.Cloud.Controllers.AdminCloud
{
    public class AdminCloudController : ApiControllerBase
    {
        public ApiResponse<ReadModel.CustomerCloudBalanceResultResponse> GetCustomerCloudBalanceResult(int userId, DateTime datetime)
        {
            var response = new ApiResponse<ReadModel.CustomerCloudBalanceResultResponse>();

            try
            {
                var readModelInterface = new TECHNO_CLOUD_ReadModelInterface(this.UserContext);

                response.Body = readModelInterface.GetCloudBalanceResult(userId, datetime);
                response.Success = true;
            }
            catch (WorkflowOperationException woex)
            {
                response = new ApiResponse<ReadModel.CustomerCloudBalanceResultResponse>(woex.MessageCode);
            }
            catch (Exception e)
            {
                response = new ApiResponse<ReadModel.CustomerCloudBalanceResultResponse>(MessageCodesCloud.ERR_CLOUD_GET_CLOUDBALANCERESULT_FAILED)
                {
                    ExceptionMessage = e.Message
                };
            }

            return response;
        }

        [HttpGet]
        public ApiResponse<PaginatedResult<ReadModel.EndlessUser>> GetEndlessUsers(int? UserID, int? pageSize, int? pageNum, string sortBy = "UserID", string sortMode = "ASC")
        {
            return ExecuteAndCatch(() =>
            {
                var response = new ApiResponse<ReadModel.CustomerCloudBalanceResultResponse>();
                var readModelInterface = new TECHNO_CLOUD_ReadModelInterface(this.UserContext);

                var validator = new GetEndlessUsersValidator(UserID, pageSize, pageNum, sortBy, sortMode);
                validator.Validate();

                var userFound = readModelInterface.GetEndlessUsers(UserID, pageSize, pageNum, sortBy, sortMode);

                return new ApiResponse<PaginatedResult<ReadModel.EndlessUser>>()
                {
                    Success = true,
                    Body = userFound
                };
            });
        }

        [HttpPut]
        public ApiResponse SetEndlessUsers(DTO.SetEndlessUserRequest request)
        {
            return ExecuteAndCatch(() =>
            {
                var validator = new SetEndlessUsersValidator(this);
                validator.Validate(request);

                return ExecuteWorkflow<DTO.SetEndlessUserRequest,
                   object>(request);
            });
        }

        protected ApiResponse ExecuteAndCatch(Action action, Action onError = null)
        {
            var result = new ApiResponse();

            try
            {
                action.Invoke();
                result.Success = true;
            }
            catch (WorkflowOperationException ex)
            {
                if (onError != null) ExecuteAndIgnoreException(onError);
                result.SetMessageCode(ex.MessageCode);
                result.ExceptionMessage = ex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                if (onError != null) ExecuteAndIgnoreException(onError);
                result.ExceptionMessage = ex.ToStringEx();
            }

            return result;
        }

        protected ApiResponse<TOut> ExecuteAndCatch<TOut>(Func<ApiResponse<TOut>> function, Action onError = null)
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
                if (onError != null) ExecuteAndIgnoreException(onError);
                result.SetMessageCode(ex.MessageCode);
                result.ExceptionMessage = ex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                if (onError != null) ExecuteAndIgnoreException(onError);
                result.ExceptionMessage = ex.ToStringEx();
            }

            return result;
        }

        protected void ExecuteAndIgnoreException(Action action)
        {
            try { action.Invoke(); }
            catch { }
        }
    }
}