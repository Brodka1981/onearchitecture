using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Cloud.Controllers.FlexibleContracts.Validators;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Web.Http;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Cloud.Controllers.FlexibleContracts
{
    public class CloudSysINTController : ApiControllerBase
    {
        [HttpPost]
        public ApiResponse SetFlexibleContract(DTO.SetFlexibleContractRequest request)
        {
            return ExecuteAndCatch(() =>
            {
                new SetFlexibleContractValidator(this).Validate(request);
                switch (request.changeType)
                {
                    case DTO.SetFlexibleContractRequest.ChangeType_Created:
                    case DTO.SetFlexibleContractRequest.ChangeType_Updated:
                        ExecuteWorkflowEx<DTO.SetFlexibleContractRequest, object>(
                            request,
                            "Aruba.Workflow.Cloud",
                            "Aruba.Workflow.Cloud.WFSetFlexibleContract_InsertUpdate",
                            isAsync: true);
                        break;

                    case DTO.SetFlexibleContractRequest.ChangeType_TakeOver:
                        ExecuteWorkflowEx<DTO.SetFlexibleContractRequest, object>(
                            request,
                            "Aruba.Workflow.Cloud",
                            "Aruba.Workflow.Cloud.WFSetFlexibleContract_TakeOver",
                            isAsync: true);
                        break;

                    case DTO.SetFlexibleContractRequest.ChangeType_Disabled:
                        ExecuteWorkflowEx<DTO.SetFlexibleContractRequest, object>(
                            request,
                            "Aruba.Workflow.Cloud",
                            "Aruba.Workflow.Cloud.WFSetFlexibleContract_Cancellation",
                            isAsync: true);
                        break;
                    /*  WFSetFlexibleContract_DurationExtension workflow is deprecated since QA-26798  */
                    //case DTO.SetFlexibleContractRequest.ChangeType_DurationExtension:
                    //    ExecuteWorkflowEx<DTO.SetFlexibleContractRequest, object>(
                    //        request,
                    //        "Aruba.Workflow.Cloud",
                    //        "Aruba.Workflow.Cloud.WFSetFlexibleContract_DurationExtension",
                    //        isAsync: true);
                    //    break;
                }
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
                result.SetMessageCode(MessageCodesCloud.ERR_FLEXIBLECONTRACT_GENERIC_ERROR);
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
                result.SetMessageCode(MessageCodesCloud.ERR_FLEXIBLECONTRACT_GENERIC_ERROR);
                result.ExceptionMessage = ex.ToStringEx();
            }

            return result;
        }

        #endregion
    }
}