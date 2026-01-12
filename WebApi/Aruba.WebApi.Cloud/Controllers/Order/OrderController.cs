using Aruba.Business.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Web.Http;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Cloud.Controllers.Order
{
    public class OrderController : ApiControllerBase
    {

        /// <summary>
        /// returns data about Anagrafica.
        /// </summary>
        /// <param name="serviceStatus"></param>
        /// <param name="name"></param>
        /// <param name="surname"></param>
        /// <param name="businessName"></param>
        /// <param name="vatNumber"></param>
        /// <param name="email"></param>
        /// <param name="taxCode"></param>
        /// <param name="country"></param>
        /// <param name="contratto"></param>
        /// <returns>A list of IntranetOrderResult</returns>
        [HttpGet]
        public ApiResponse<IntranetAnagraficaResult> GetAnagraficaIntranet([FromUri] int[] serviceStatus = null,
            string name = null, string surname = null, string businessName = null, string vatNumber = null,
            string email = null, string taxCode = null, string country = null, string contratto = null)
        {
            var response = new ApiResponse<IntranetAnagraficaResult>();

            try
            {
                var readModel = new Interfaces.ReadModel.TECHNO_CLOUD_ReadModelInterface(UserContext);
                response.Body = readModel.GetAnagraficaIntranet(serviceStatus,
                    name, surname, businessName, vatNumber, email, taxCode, country, contratto);
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(MessageCodesCloud.ERR_ORDER_GET_ANAGRAFICA_INTRANET_FAILED);
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        /// <summary>
        /// returns data about orders along with other usefull related information.
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="serviceStatus"></param>
        /// <param name="paymentStatus"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <param name="login"></param>
        /// <param name="name"></param>
        /// <param name="surname"></param>
        /// <param name="businessName"></param>
        /// <param name="vatNumber"></param>
        /// <param name="email"></param>
        /// <param name="taxCode"></param>
        /// <param name="userId"></param>
        /// <param name="account"></param>
        /// <param name="country"></param>
        /// <param name="voucherCode"></param>
        /// <param name="isAutoRecharge"></param>
        /// <param name="orderStatus"></param>
        /// <param name="isFirstOrder"></param>
        /// <param name="orderType"></param>
        /// <param name="companyId"></param>
        /// <param name="salesArea"></param>
        /// <param name="currentPage"></param>
        /// <param name="pageSize"></param>
        /// <param name="userIds">list of user Ids separated by ',' es. "1,2,3"</param>
        /// <returns>A list of IntranetOrderResult</returns>
        [HttpGet]
        public ApiResponse<IntranetOrderResult> GetOrdersIntranet(int? orderId = null,
            [FromUri]int[] serviceStatus = null, int? paymentStatus = null, DateTime? fromDate = null, DateTime? toDate = null,
            string login = null, string name = null, string surname = null, string businessName = null, string vatNumber = null,
            string email = null, string taxCode = null, int? userId = null, string account = null, string country = null, string voucherCode = null,
            int? orderStatus = null, bool? isFirstOrder = null, int? orderType = null, int? companyId = null, int? salesArea = null, bool? isAutoRecharge = null,
            int? currentPage = null, int? pageSize = null, string userIds = null)
        {
            var response = new ApiResponse<IntranetOrderResult>();

            try
            {
                var readModel = new Interfaces.ReadModel.TECHNO_CLOUD_ReadModelInterface(UserContext);
                response.Body = readModel.GetOrdersIntranet(orderId, serviceStatus, paymentStatus, fromDate, toDate,
                    login, name, surname, businessName, vatNumber, email, taxCode, userId, account, country, voucherCode, orderStatus, 
                    isFirstOrder, orderType, companyId, salesArea, isAutoRecharge, currentPage, pageSize, userIds.ToListInt());
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(MessageCodesCloud.ERR_ORDER_GET_ORDERS_INTRANET_FAILED);
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        /// <summary>
        /// returns order types used by intranet UI dropdown
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ApiResponse<IntranetOrderTypesResult> GetOrderTypesIntranet()
        {
            var response = new ApiResponse<IntranetOrderTypesResult>();

            try
            {
                var readModel = new Interfaces.ReadModel.TECHNO_CLOUD_ReadModelInterface(UserContext);
                response.Body = readModel.GetOrderTypesIntranet();
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(MessageCodesCloud.ERR_ORDER_GET_ORDER_TYPES_INTRANET_FAILED);
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        public ApiResponse<CloudOrderResult> PostOrderCloudRechargeCredit([FromBody] DTO.CustomerOrder value, bool? validateOnly = null, int? idRivAna = null)
        {
            var cloudOrder = OrderHelper.MapCustomerOrderToCloudOrder(value);

            cloudOrder.IdRivAna = idRivAna;
            cloudOrder.Login = UserContext.UserName;

            if (cloudOrder != null)
            {
                var validator = new CloudOrderValidator(this);
                validator.Validate(cloudOrder);

                if (validateOnly.HasValue && validateOnly == true)
                {
                    return new ApiResponse<CloudOrderResult>() { Success = true };
                }
                else
                {
                    return ExecuteWorkflow<DTO.CloudOrder, CloudOrderResult>(cloudOrder);
                }

            }
            else
            {
                return new ApiResponse<CloudOrderResult>() { Success = false };
            }

        }

        public ApiResponse<CloudOrderResult> PostOrderCloudRechargeCreditAdmin([FromBody] DTO.ResellerOrderCloud value, bool? validateOnly = null, 
            int? idRivAna = null, int? idAreaVendita = null)
        {
            var cloudOrder = OrderHelper.MapResellerOrderCloudToCloudOrder(value);

            if (cloudOrder != null)
            {
                cloudOrder.IdRivAna = idRivAna;
                cloudOrder.IdAreaVendita = idAreaVendita;

                var validator = new CloudOrderValidator(this);
                validator.Validate(cloudOrder);

                if (validateOnly.HasValue && validateOnly == true)
                {
                    return new ApiResponse<CloudOrderResult>() { Success = true };
                }
                else
                {
                    return ExecuteWorkflow<DTO.CloudOrder, CloudOrderResult>(cloudOrder);
                }
            }
            else
            {
                return new ApiResponse<CloudOrderResult>() { Success = false };
            }

        }

        /// <summary>
        /// Gets order items and aggregates cloud computing recharge details
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns>A list of Cloud Order Items With recharge details </returns>
        [HttpGet]
        public ApiResponse<IEnumerable<CloudOrderItemWithRechargeDetail>> GetOrderItemsWithRechargeDetail(int orderId)
        {
            ApiResponse<IEnumerable<CloudOrderItemWithRechargeDetail>> response;
            try
            {

                var model = new Interfaces.ReadModel.TECHNO_CLOUD_ReadModelInterface(UserContext);

                response = new ApiResponse<IEnumerable<CloudOrderItemWithRechargeDetail>>
                {
                    Body = model.GetOrderItemsWithRechargeDetail(orderId),
                    Success = true
                };

            }
            catch (Exception ex)
            {

                response =
                    new ApiResponse<IEnumerable<CloudOrderItemWithRechargeDetail>>(
                        MessageCodesCloud.ERR_CLOUD_GET_ITEMS_FAILED)
                    {
                        ExceptionMessage = ex.ToString()
                    };
            }

            return response;

        }

        /// <summary>
        /// Method to update an order item detail. No exception should be thrown
        /// </summary>
        /// <param name="orderItemDetail">An order item detail DTO</param>
        /// <returns>An ApiResponse object with the update affected records as value</returns>
        [HttpPut]
        public ApiResponse<int> PutOrderItemDetails(Business.DTO.CloudOrderItemDetail orderItemDetail)
        {
            ApiResponse<int> response;
            try
            {
                if (orderItemDetail != null)
                {
                    var validator = new CloudOrderItemDetailValidator(this);
                    validator.Validate(orderItemDetail);
                }

                response = ExecuteWorkflow<Business.DTO.CloudOrderItemDetail, int>(orderItemDetail);
            }
            catch (Exception ex)
            {
                response =
                    new ApiResponse<int>(
                        MessageCodesCloud.ERR_CLOUD_PUT_ORDER_ITEM_DETAILS_FAILED.AddPar(new { orderItemDetail.OrderDetailId }))
                    {
                        ExceptionMessage = ex.ToString()
                    };
            }

            return response;

        }

        [HttpPost]
        public ApiResponse<int> PostRephraseOrderAdmin([FromBody] DTO.CloudRephraseOrder orderToRephrase)
        {
            ApiResponse<int> response = new ApiResponse<int>();

            try
            {
                var validator = new CloudPostRephraseOrderValidator(this);
                validator.Validate(orderToRephrase);

                response = ExecuteWorkflow<DTO.CloudRephraseOrder, int>(orderToRephrase);
                response.Success = true;
            }
            catch (WorkflowOperationException woex)
            {
                response = new ApiResponse<int>(woex.MessageCode);
            }
            catch (Exception e)
            {
                response = new ApiResponse<int>(MessageCodesCloud.ERR_POST_REPHRASE_ORDER_ADMIN_GENERIC.AddPar(orderToRephrase.OrderID))
                {
                    ExceptionMessage = e.Message
                };
            }

            return response;
        }


        /// <summary>
        /// Rephrase orders related to the vat number passed into incoming parameter. 
        /// This means that orders belonging to different anagraficas or different logins, hence cloud computing services, 
        /// will be rephrased.
        /// After the rephrasing operations, a vat rate is assingned to every anagrafica involved, by calling moss service 
        /// </summary>
        /// <param name="rephraseOrdersRequest"></param>
        /// <returns>only a true false</returns>
        [HttpPost]
        public ApiResponse<RephraseOrdersCloudResponse> PostRephraseOrdersAdmin([FromBody] DTO.CloudRephraseOrdersRequest rephraseOrdersRequest)
        {
            ApiResponse<RephraseOrdersCloudResponse> response;

            try
            {
                var validator = new CloudPostRephraseOrdersRequestValidator(this);

                validator.Validate(rephraseOrdersRequest);

                response = ExecuteWorkflow<DTO.CloudRephraseOrdersRequest, RephraseOrdersCloudResponse>(rephraseOrdersRequest);
            }
            catch (WorkflowOperationException woex)
            {
                response = new ApiResponse<RephraseOrdersCloudResponse>(woex.MessageCode);
            }
            catch (Exception e)
            {
                response = new ApiResponse<RephraseOrdersCloudResponse>(MessageCodesCloud.ERR_REPHRASE_ORDERS_ADMIN_GET_CLOUD_ORDER.AddPar(rephraseOrdersRequest.VatNumber))
                {
                    ExceptionMessage = e.Message
                };
            }

            return response;
        }

    }
}
