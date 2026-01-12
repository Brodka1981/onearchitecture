using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using System.Web.Http;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Business.DTO;
using Aruba.Workflow.WebApi.Common.Validators;
using Aruba.Business.ReadModel.Enums;
using Aruba.Business.ReadModel.AUTH;

namespace Aruba.Workflow.WebApi.Controllers.Order
{
    public class OrderController : ApiControllerBase
    {


        public ApiResponse<ReadModel.OrderInfoResult> GetOrders(string companyCode = null, string brandCode = null, int? orderStatusID = null,
            string orderCode = null, string username = null, string currencyCode = null, string firstName = null, string lastName = null,
            string businessName = null, string fiscalCode = null, string vatNumber = null, DateTime? orderDateUtcBegin = null,
            DateTime? orderDateUtcEnd = null, DateTime? paymentDateTimeUtcBegin = null, DateTime? paymentDateUtcEnd = null,
            DateTime? processedDateUtcBegin = null, DateTime? processedDateUtcEnd = null, int? currentPage = null, int? pageSize = null, int? orderPaymentStatusID = null, bool? includeResidualAmount = false, string sortBy = null, string sortMode = null)
        {
            var response = new ApiResponse<ReadModel.OrderInfoResult> { Success = false };

            var request = Helper.GetApiRequest();
            if (request == null)
                return response;

            var orderInfoResult = new ReadModel.OrderInfoResult();

            try
            {
                var isOperatorOrAdmin = IsOperator || IsAdmin;

                var readModel = new COMM_ReadModelInterface(UserContext);
                orderInfoResult = readModel.GetOrders(companyCode, brandCode, isOperatorOrAdmin ? null : UserContext.SubjectCode, orderStatusID, orderCode, username,
                    currencyCode, firstName, lastName, businessName, fiscalCode, vatNumber, orderDateUtcBegin, orderDateUtcEnd,
                    paymentDateTimeUtcBegin, paymentDateUtcEnd, processedDateUtcBegin, processedDateUtcEnd, currentPage, pageSize, orderPaymentStatusID, includeResidualAmount, sortBy, sortMode);
            }
            catch (Exception e)
            {
                return new ApiResponse<ReadModel.OrderInfoResult>(MessageCodesOrder.ERR_ORDER_GET_ORDERS_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            response.Body = orderInfoResult;
            response.Success = true;

            return response;
        }

        public ApiResponse<ReadModel.OrderGroupResult> GetOrdersAruba(int? id, string serviceTypes, string login, int? statusID, string orderID = null, string sortBy = null, string sortMode = null, int? currentPage = null, int? pageSize = null)
        {
            var response = new ApiResponse<ReadModel.OrderGroupResult>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
                return response;          

            try
            {

                var commReadModel = new COMM_ReadModelInterface(UserContext);


                if (IsCustomer && (!string.IsNullOrEmpty(login) && login != UserContext.UserName))
                {
                    response.Body = new ReadModel.OrderGroupResult
                    {
                        OrderInfoResult = new ReadModel.OrderInfoResult
                        {
                            CurrentPage = currentPage,
                            TotRec = 0,
                            OrderInfoList = new List<ReadModel.OrderInfo>()
                        }
                    };
                }
                else
                {
                    response.Body = commReadModel.GetOrdersAruba(id, serviceTypes, login, orderID, statusID, sortBy, sortMode, currentPage, pageSize, IsCustomer && id.HasValue ? UserContext.IDAnagraficaTechnorail : null);
                }
                response.Success = true;
            }
            catch (Exception ex)
            {
                return
                    new ApiResponse<ReadModel.OrderGroupResult>(MessageCodesDcsOrder.ERR_DCSORDER_GETORDERS_FAILED)
                    {
                        ExceptionMessage = ex.ToString()
                    };
            }

            return response;
        }

        public ApiResponse<ReadModel.Order> GetOrder(string orderCode)
        {
            var response = new ApiResponse<ReadModel.Order> { Success = false };

            var request = Helper.GetApiRequest();
            if (request == null)
                return response;

            var order = new ReadModel.Order();

            try
            {
                var readModel = new COMM_ReadModelInterface(UserContext);
                order = readModel.GetOrderDetail(orderCode);
            }
            catch (Exception e)
            {
                return new ApiResponse<ReadModel.Order>(MessageCodesOrder.ERR_ORDER_GET_ORDER_FAILED)
                {
                    ExceptionMessage = e.ToString(),
                    Success = false                    
                };
            }

            response.Body = order;
            response.Success = true;

            return response;
        }

        public ApiResponse<ReadModel.OrderTotal> GetTotalOfOrder(string orderCode)
        {
            var response = new ApiResponse<ReadModel.OrderTotal> { Success = false };

            var request = Helper.GetApiRequest();
            if (request == null)
                return response;            

            try
            {
                var readModel = new TECHNO_COMM_ReadModelInterface(UserContext);
                var result = readModel.GetOrderTotal(orderCode);

                if(result!=null && result.CustomerId != UserContext.IDAnagraficaTechnorail)
                {
                    return new ApiResponse<ReadModel.OrderTotal>(MessageCodesOrder.ERR_ORDER_GET_TOTALORDER_NOT_ALLOWED)
                    {                        
                        Success = false
                    };
                }

                response.Body = result;
                response.Success = true;
                return response;
            }
            catch (Exception e)
            {
                return new ApiResponse<ReadModel.OrderTotal>(MessageCodesOrder.ERR_ORDER_GET_TOTALORDER_FAILED)
                {
                    ExceptionMessage = e.ToString(),
                    Success = false
                };
            }           
        }

        /// <summary>
        /// Creates a new order.
        /// </summary>
        /// <param name="value">The order data.</param>
        /// <param name="validateOnly">true to only validate input data without creating the new customer.</param>
        /// <returns>OrderCode of the Order just inserted</returns>
        public ApiResponse<string> PostOrder([FromBody]DTO.CustomerOrder value, bool? validateOnly = false)
        {
            var response = new ApiResponse<string>() { Success = false };

            try
            {
                var internalOrder = new CustomerOrderInternal(value);

                var validator = new PostOrderValidator(this);
                validator.Validate(internalOrder.Order);

                if (!validateOnly.HasValue || !validateOnly.Value)
                {
                    var orderEngineCalcolator = new OrderCalculationEngine(UserContext);
                    var lstPriceTypeToConsider = new List<int>() { 1, 2 };
                    orderEngineCalcolator.FillOrderWithPrices(internalOrder.Order, lstPriceTypeToConsider);

                    response = ExecuteWorkflow<DTO.CustomerOrderInternal, string>(internalOrder);
                }
                else
                {
                    response.Success = true;
                }
                
            }
            catch (WorkflowOperationException wex)
            {
                response.Success = false;
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }

            return response;
        }


        /// <summary>
        /// Modify a order.
        /// </summary>
        /// <param name="value">The order data to modify.</param>
        /// <param name="validateOnly">true to only validate input data without modify Order</param>
        /// <returns>Success if true</returns>
        public ApiResponse<bool> PutOrder([FromBody]DTO.ModifiedOrderStatus value, bool? validateOnly = false)
        {
            var response = new ApiResponse<bool>() { Success = false };

            try
            {
                var validator = new PutOrderValidator(this);
                validator.Validate(value);

                if (!validateOnly.HasValue || !validateOnly.Value)
                {
                    response = ExecuteWorkflow<DTO.ModifiedOrderStatus, bool>(value);
                }
            }
            catch (WorkflowOperationException wex)
            {
                response.Success = false;
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }

            return response;
        }

         /// <summary>
       /// Modify a order.
        /// </summary>
        /// <param name="value">The order data to modify.</param>
        /// <param name="validateOnly">true to only validate input data without modify Order</param>
        /// <returns>Success if true</returns>
        public ApiResponse<bool> PutOrderAdmin([FromBody]DTO.ModifiedOrderStatus value, bool? validateOnly = false)
        {
            var response = new ApiResponse<bool>() { Success = false };

            try
            {
                var validator = new PutOrderAdminValidator(this);
                validator.Validate(value);

                if (!validateOnly.HasValue || !validateOnly.Value)
                {
                    response = ExecuteWorkflow<DTO.ModifiedOrderStatus, bool>(value);
                }
            }
            catch (WorkflowOperationException wex)
            {
                response.Success = false;
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }

            return response;
        }
    }
}
