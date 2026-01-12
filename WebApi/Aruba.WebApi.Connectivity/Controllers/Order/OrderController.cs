using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System.Web.Http;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers.Connectivity
{
    public class OrderController : ApiControllerBase
    {
        public ApiResponse<ReadModel.ConnectivityOrderResult> PostOrderConnectivity([FromBody] DTO.CustomerOrder customerOrder, bool isDryRun = false)
        {
            if (customerOrder == null) return new ApiResponse<ReadModel.ConnectivityOrderResult> { Success = false };

            var orderHelper = OrderHelper.ForArubaCart(UserContext);

            // initial validation (common)
            var initialValidator = new InitialOrderValidator(this, orderHelper);
            initialValidator.Validate(new DTO.OrderInternal(customerOrder.Order));

            // mapping
            DTO.ConnectivityOrder connectivityOrder = orderHelper.MapCustomerOrderToConnectivityOrder(customerOrder);

            // specific validation
            var validator = new OrderValidator(this, orderHelper);
            validator.Validate(connectivityOrder);

            if (isDryRun)
            {
                return new ApiResponse<ReadModel.ConnectivityOrderResult> { Success = true };
            }

            return ExecuteWorkflow<DTO.ConnectivityOrder, ReadModel.ConnectivityOrderResult>(connectivityOrder);
        }

        public ApiResponse<ReadModel.ConnectivityOrderResult> PostOrderPianetaFibra([FromBody] DTO.CustomerOrder customerOrder, bool isDryRun = false)
        {
            if (customerOrder == null) return new ApiResponse<ReadModel.ConnectivityOrderResult> { Success = false };

            var orderHelper = OrderHelper.ForPianetaFibraApi(UserContext);

            orderHelper.AdjustPianetaFibraApiOrder(customerOrder);

            // initial validation (common)
            var initialValidator = new InitialOrderValidator(this, orderHelper);
            initialValidator.Validate(new DTO.OrderInternal(customerOrder.Order));

            // mapping
            DTO.ConnectivityOrder connectivityOrder = orderHelper.MapCustomerOrderToConnectivityOrder(customerOrder);

            // specific validation
            var validator = new OrderValidator(this, orderHelper);
            validator.Validate(connectivityOrder);

            if (isDryRun)
            {
                return new ApiResponse<ReadModel.ConnectivityOrderResult> { Success = true };
            }

            return ExecuteWorkflow<DTO.ConnectivityOrder, ReadModel.ConnectivityOrderResult>(connectivityOrder);
        }

        public ApiResponse<ReadModel.FiberNotificationEmptyResult> PostConnectivityOrderAutoPayNotification(DTO.ConnectivityOrderAutoPayNotification notification)
        {
            return ExecuteWorkflowEx<DTO.ConnectivityOrderAutoPayNotification, ReadModel.FiberNotificationEmptyResult>(notification, "Aruba.Workflow.Connectivity", "Aruba.Workflow.Connectivity.WFNotifyConnectivityOrderAutoPay", true);
        }
    }
}