using Aruba.Interfaces.Common;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Cloud.Controllers.FlexibleContracts.Validators;
using Aruba.WebApi.Cloud.Extensions;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Web.Http;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Cloud.Controllers.FlexibleContracts
{
    public class FlexibleContractsController : ApiControllerBase
    {
        public ApiResponse<PaginatedResult<RM.CloudFlexibleContract>> GetFlexibleContracts(int pageSize, int pageNum,
            int? userID = null, string login = null, DateTime? creationDateFromUtc = null, DateTime? creationDateToUtc = null,
            int? contractStatusFilter = null, string companyCode = null)
        {
            return ExecuteAndCatch(() =>
            {
                if (pageNum <= 0 || pageSize <= 0)
                    throw new WorkflowOperationException(MessageCodesCloud.VLD_FLEXIBLECONTRACT_INVALID_PAGING);
                //contractStatusFilter può essere nullo oppure deve essere compreso tra 0 e 2
                if (contractStatusFilter != null && (contractStatusFilter < 0 || contractStatusFilter > 2))
                    throw new WorkflowOperationException(MessageCodesCloud.VLD_FLEXIBLECONTRACT_INVALID_CONTRACT_STATUS_FILTER);

                var readModelInterface = new TECHNO_CLOUD_ReadModelInterface(UserContext);
                var items = readModelInterface.GetFlexibleContracts(pageSize, pageNum, userID, login, creationDateFromUtc,
                    creationDateToUtc, contractStatusFilter, companyCode, null, null, null, null);
                return new ApiResponse<PaginatedResult<RM.CloudFlexibleContract>>
                {
                    Success = true,
                    Body = items
                };
            });
        }

        [HttpPost]
        public ApiResponse<RM.SaveFlexibleContractResult> CreateFlexibleContract(DTO.CreateFlexibleContractRequest request)
        {
            return ExecuteAndCatch(() =>
            {
                new CreateFlexibleContractValidator(this).Validate(request);

                var dto = new DTO.CloudFlexibleContract()
                {
                    Login = request.Login,
                    CompanyCode = request.CompanyCode,
                    LanguageCode = request.LanguageCode,
                    InvoiceFrequency = request.InvoiceFrequency,
                    Note = request.Note,
                    OperatorName = request.OperatorName,
                    InitialParameters = JsonSerializer.ObjectToString(new RM.FlexibleContractInitialParameters
                    {
                        PaymentTypeID = request.PaymentTypeID,
                        Overdraft = request.Overdraft,
                        SysINTCallback = request.SysINTCallback,
                        xCorrelationId = request.xCorrelationId,
                        ContractVersion = request.ContractVersion
                    }),
                    ContractCode = request.ContractCode,
                    OfferCode = request.OfferCode,
                    MonthsContractDuration = request.MonthsContractDuration,
                    HideContractInCustomerArea = request.HideContractInCustomerArea
                };

                var result = 
                    ExecuteWorkflow<DTO.CloudFlexibleContract, RM.SaveFlexibleContractResult>(dto)
                        .ThrowExceptionIfFailed();

                return new ApiResponse<RM.SaveFlexibleContractResult>
                {
                    Success = true,
                    Body = result
                };
            });
        }

        [HttpPost]
        public ApiResponse UpdateFlexibleContractStatus(DTO.UpdateFlexibleContractStatus request)
        {
            return ExecuteAndCatch(() =>
            {
                ExecuteWorkflow<DTO.UpdateFlexibleContractStatus, RM.UpdateFlexibleContractStatusResult>(request, 
                    new UpdateFlexibleContractStatusValidator(this))
                        .ThrowExceptionIfFailed();
            });
        }

        [HttpPost]
        public ApiResponse UpdateFlexibleContract(DTO.UpdateFlexibleContract request)
        {
            return ExecuteAndCatch(() =>
            {
                ExecuteWorkflow<DTO.UpdateFlexibleContract, RM.UpdateFlexibleContractResult>(request)
                    .ThrowExceptionIfFailed();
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
