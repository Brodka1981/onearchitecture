using Aruba.Interfaces.ReadModel;
using Aruba.WebApi.Connectivity.Controllers.RevertedSdd.Validators;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Web.Http;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers.RevertedSdd
{
    public class FiberRevertedSddController : ApiControllerBase
    {
        public ApiResponse<ReadModel.FiberServiceRevertedSddOrderResult> GetOrders([FromUri] DTO.FiberServiceRevertedSddOrderFilterParameters filterParameters)
        {
            var response = new ApiResponse<ReadModel.FiberServiceRevertedSddOrderResult>();

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                response.Body = deliveryReadModelInterface.GetFiberServiceRevertedSddOrdersInfo(
                    orderId: filterParameters.OrderId,
                    ofResourceId: filterParameters.OFResourceId,
                    login: filterParameters.Login,
                    connectivityStatus: filterParameters.LineStatus,
                    isProcessed: filterParameters.IsProcessed,
                    isResolved: false,
                    sortBy: filterParameters.SortBy,
                    sortMode: filterParameters.SortMode,
                    currentPage: filterParameters.CurrentPage,
                    pageSize: filterParameters.PageSize);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_REVERTEDSDD_GETORDERSEXCEPTION);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        [HttpPost]
        public ApiResponse<ReadModel.UpdateFiberRevertedSddStatusResult> UpdateRevertedSddStatus([FromBody] DTO.UpdateFiberRevertedSddStatusRequest request)
        {
            return ExecuteWorkflow<DTO.UpdateFiberRevertedSddStatusRequest, ReadModel.UpdateFiberRevertedSddStatusResult>(request, new UpdateRevertedSddStatusValidator(this));
        }
    }
}