using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System.Web.Http;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.WebApi.Controllers.Order
{
    public class OrderPaymentController : ApiControllerBase
    {
        public ApiResponse<ReadModel.ArubaOrderPayedResult> PostArubaOrderPayment([FromBody]DTO.ArubaOrderPayed value)
        {
            return ExecuteWorkflow<DTO.ArubaOrderPayed, ReadModel.ArubaOrderPayedResult>(value);
        }

    }
}
