using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Web.Http;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Office365.Controllers.Order
{
    public class OrderController : ApiControllerBase
    {
        public ApiResponse<string> PostOrderOffice365([FromBody] DTO.CustomerOrder value,int? idOffice365 = null, bool? validateOnly = false)
        {
            var isRenew = idOffice365.HasValue;            
            var response = new ApiResponse<string>();
            
            try
            {                
                //Convert into OrderInternal
                var office365OrderInternal = new DTO.Office365OrderInternal(value);
                office365OrderInternal.Order.IdToRenew = idOffice365;
                
                //Set IsRenewal flag
                office365OrderInternal.Order.IsRenewal = isRenew;

                //Validation
                var validator = new PostOrderOffice365Validator(this);
                validator.Validate(office365OrderInternal.Order);

                //Call WF for Order
                var workflowResult = ExecuteWorkflow<DTO.Office365OrderInternal, RM.OrderResult>(office365OrderInternal);

                response = new ApiResponse<string>(workflowResult);
                if (workflowResult.Success && workflowResult.Body != null)
                {
                    response.Body = workflowResult.Body.OrderID.ToString();
                }
                
            }
            catch (WorkflowOperationException ex)
            {
                response.SetMessageCode(ex.MessageCode);
                response.ExceptionMessage = ex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesOffice365.ERR_OFFICE365ORDER_SAVEORDER_FAILED);
                response.ExceptionMessage = ex.ToStringEx();
            }

            return response;
        }

        [HttpPut]
        public ApiResponse PutCancelOrder(int orderId)
        {
            var response = new ApiResponse()
            {
                Success = false
            };

            try
            {
                var tReadModel = new TECHNO_SERV_ReadModelInterface(UserContext);

                var orderInfo = tReadModel.GetOrderDetailsForCancellation(orderId);
                if (orderInfo == null)
                    return new ApiResponse<bool>(MessageCodesOrder.ERR_ORDER_CANCEL_FAILED);
                
                if (orderInfo.PaymentId.HasValue)
                    return new ApiResponse<bool>(MessageCodesOrder.VLD_ORDER_CANCEL_ORDER_HAS_BEEN_PAID);

                if (orderInfo.ActivationDate.HasValue)
                    return new ApiResponse<bool>(MessageCodesOrder.VLD_ORDER_CANCEL_ORDER_HAS_BEEN_PROCESSED);

                if (orderInfo.Cancelled)
                    return new ApiResponse<bool>(MessageCodesOrder.VLD_ORDER_CANCEL_ORDER_ALREDY_CANCELLED);

                var result = tReadModel.CancelOrder(orderId);
                if (result.HasValue && result.Value == 1)
                    response.Success = true;
                else
                    return new ApiResponse<bool>(MessageCodesOrder.ERR_ORDER_CANCEL_FAILED);

            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>(MessageCodesOrder.ERR_ORDER_CANCEL_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }

            return response;
        }
    }
}
