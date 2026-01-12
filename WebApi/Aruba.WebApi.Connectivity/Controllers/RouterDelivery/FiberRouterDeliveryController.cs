using Aruba.Interfaces.ReadModel;
using Aruba.WebApi.Connectivity.Controllers.RouterDelivery.Validators;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Web.Http;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers.RouterDelivery
{
    public class FiberRouterDeliveryController : ApiControllerBase
    {
        [HttpPost]
        public ApiResponse<ReadModel.UpdateFiberRouterDeliveryStatusResult> UpdateDeliveryStatus([FromBody] DTO.UpdateFiberRouterDeliveryStatusRequest request)
        {
            return ExecuteWorkflow<DTO.UpdateFiberRouterDeliveryStatusRequest, ReadModel.UpdateFiberRouterDeliveryStatusResult>(request, new UpdateFiberRouterDeliveryStatusValidator(this));
        }

        [HttpGet]
        public ApiResponse<ReadModel.FiberServiceRouterReturnResult> GetRouterReturns([FromUri] DTO.FiberServiceRouterReturnParameters parameters)
        {
            var response = new ApiResponse<ReadModel.FiberServiceRouterReturnResult>();

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                response.Body = deliveryReadModelInterface.GetFiberServiceRouterReturns(
                    ofResourceId: parameters.OfResourceId,
                    pickupCode: parameters.PickupCode,
                    routerReturnStatus: parameters.RouterReturnStatus,
                    routerReturnOrderId: parameters.RouterReturnOrderId,
                    serviceId: parameters.ServiceId,
                    orderCustomerType: parameters.OrderCustomerType,
                    sortBy: parameters.SortBy,
                    sortMode: parameters.SortMode,
                    currentPage: parameters.CurrentPage,
                    pageSize: parameters.PageSize);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_ROUTERRETURN_GETROUTERRETURNS_OPERATIONFAILURE);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        [HttpPost]
        public ApiResponse<ReadModel.UpdateFiberRouterReturnResult> UpdateRouterReturn([FromBody] DTO.UpdateFiberRouterReturnRequest request)
        {
            return ExecuteWorkflow<DTO.UpdateFiberRouterReturnRequest, ReadModel.UpdateFiberRouterReturnResult>(request, new UpdateRouterReturnValidator(this));
        }
    }
}