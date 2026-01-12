using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Web.Http;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Cloud.Controllers.Migration
{
    public class CloudMigrationController : ApiControllerBase
    {
        [HttpPost]
        public ApiResponse<RM.ChangeCloudOwnershipResult> ChangeCloudOwnership(DTO.ChangeCloudOwnershipRequest request)
        {
            var validator = new CloudMigrationValidator(this);
            validator.Validate(request);

            return ExecuteAndCatch(() =>
            {
                return ExecuteWorkflow<DTO.ChangeCloudOwnershipRequest, RM.ChangeCloudOwnershipResult>(request);
            });
        }

        [HttpPost]
        public ApiResponse<RM.AddCloudUserResult> AddCloudUser(DTO.AddCloudUserRequest request)
        {
            var validator = new CloudMigrationValidator(this);
            validator.Validate(request);

            return ExecuteAndCatch(() =>
            {
                return ExecuteWorkflow<DTO.AddCloudUserRequest, RM.AddCloudUserResult>(request);
            });
        }

        [HttpPost]
        public ApiResponse AddCloudServices(DTO.AddCloudServicesRequest request)
        {
            var validator = new CloudMigrationValidator(this);
            validator.Validate(request);

            return ExecuteAndCatch(() =>
            {
                return ExecuteWorkflow<DTO.AddCloudServicesRequest, object>(request);
            });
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
                result.SetMessageCode(MessageCodesCloud.ERR_SD_MIGRATION_GENERIC_ERROR);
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
                result.SetMessageCode(MessageCodesCloud.ERR_SD_MIGRATION_GENERIC_ERROR);
                result.ExceptionMessage = ex.ToStringEx();
            }

            return result;
        }

        #endregion
    }
}