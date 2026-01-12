using Aruba.WebApi.Connectivity.Controllers.AutoRenew.Validators;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System.Web.Http;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers.AutoRenew
{
    public class AutoRenewController : ApiControllerBase
    {
        [HttpPost]
        public ApiResponse<ReadModel.SetConnectivityAutoRenewResult> SetConnectivityAutoRenew([FromBody]DTO.SetConnectivityAutoRenewParameter par)
        {
            par.AddressIp = Helper.GetApiRequest().ClientIP;
            return ExecuteWorkflow<DTO.SetConnectivityAutoRenewParameter, ReadModel.SetConnectivityAutoRenewResult>(par, new SetConnectivityAutoRenewValidator(this));
        }

        [HttpPost]
        public ApiResponse<ReadModel.DisableFiberAutoPayResult> DisableFiberAutoPay([FromBody] DTO.DisableFiberAutoPayRequest request)
        {
            return ExecuteWorkflow<DTO.DisableFiberAutoPayRequest, ReadModel.DisableFiberAutoPayResult>(request, new DisableFiberAutoPayValidator(this));
        }
    }
}
