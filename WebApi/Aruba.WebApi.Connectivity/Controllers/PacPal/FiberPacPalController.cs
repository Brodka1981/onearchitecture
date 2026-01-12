using Aruba.WebApi.Connectivity.Controllers.PacPal.Validators;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System.Web.Http;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers.PacPal
{
    public class FiberPacPalController : ApiControllerBase
    {
        [HttpPost]
        public ApiResponse<ReadModel.CreateFiberPacPalServiceResult> CreateService([FromBody] DTO.CreateFiberPacPalServiceRequest request)
        {
            return ExecuteWorkflow<DTO.CreateFiberPacPalServiceRequest, ReadModel.CreateFiberPacPalServiceResult>(request, new CreateServiceValidator(this));
        }
    }
}
