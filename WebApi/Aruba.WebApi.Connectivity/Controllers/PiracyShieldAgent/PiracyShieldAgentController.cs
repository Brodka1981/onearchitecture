using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System.Web.Http;
using ReadModel = Aruba.Business.ReadModel;
using DTO = Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using System;
using Aruba.Interfaces.ReadModel;
using Aruba.WebApi.Connectivity.Controllers.PiracyShieldAgent.Validators;

namespace Aruba.WebApi.Connectivity.Controllers.PiracyShieldAgent
{
    public class PiracyShieldAgentController : ApiControllerBase
    {
        [HttpGet]
        public ApiResponse<ReadModel.PiracyShieldAgentItemsResult> GetItems([FromUri] DTO.PiracyShieldAgentItemsParameter filterParameters)
        {
            var response = new ApiResponse<ReadModel.PiracyShieldAgentItemsResult>();

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                response.Body = deliveryReadModelInterface.GetPSAItems(
                    ticketId: filterParameters.TicketId,
                    type: filterParameters.Type,
                    processingStatusId: filterParameters.ProcessingStatus,
                    value: filterParameters.Value,
                    sortBy: filterParameters.SortBy,
                    sortMode: filterParameters.SortMode,
                    currentPage: filterParameters.CurrentPage,
                    pageSize: filterParameters.PageSize);
                response.Success = true;
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_PIRACYSHIELDAGENT_GETITEMS);
                response.ExceptionMessage = ex.ToString();
            }
            return response;
        }

        [HttpPost]
        public ApiResponse<ReadModel.PiracyShieldAgentProcessItemsResult> ProcessItems([FromBody] DTO.PiracyShieldAgentProcessItemsRequest request)
        {
            return ExecuteWorkflow<DTO.PiracyShieldAgentProcessItemsRequest, ReadModel.PiracyShieldAgentProcessItemsResult>(request, new ProcessItemsValidator(this));
        }
    }
}