using System;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;

namespace Aruba.WebApi.Connectivity.Controllers.OpenFiber.Helpers
{
    class NoticeProcessingHelper
    {
        public ApiResponse<TResult> ProcessNotice<TNotice, TResult>(ApiControllerBase controller, string notificationId, TNotice notice, ApiControllerValidatorBase<TNotice> noticeValidator, INoticeValidationResultFormatter<TResult> noticeValidationResultFormatter)
        {
            ApiResponse<TResult> response = null;

            try
            {
                noticeValidator.Validate(controller.Helper.GetApiRequest(notice));
            }
            catch (NoticeValidationException ex)
            {
                response = new ApiResponse<TResult>(ex.MessageCode)
                {
                    Body = noticeValidationResultFormatter.ToValidationResult(ex, notificationId)
                };
            }
            catch (WorkflowOperationException ex)
            {
                response = new ApiResponse<TResult>(ex.MessageCode);
            }
            catch (Exception ex)
            {
                response = new ApiResponse<TResult>(MessageCodesConnectivity.ERR_CONNECTIVITY_PROVISIONING_OPENFIBERNOTICE_VALIDATIONPROCESSINGFAILURE)
                {
                    ExceptionMessage = ex.ToString()
                };
            }

            if (response == null)
            {
                response = controller.ExecuteWorkflow<TNotice, TResult>(notice);
            }

            return response;
        }
    }
}