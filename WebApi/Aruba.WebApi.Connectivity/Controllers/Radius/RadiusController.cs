using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Connectivity.Controllers.FiberService.Validators;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers.Radius
{
    public class RadiusController : ApiControllerBase
    {        

        [HttpPost]
        public ApiResponse<ReadModel.ChangeFreeAdslPasswordResponse> SynchronizeFreeAdslPassword([FromBody]DTO.ChangeFreeAdslPasswordRequest request)
        {
            var result = new ApiResponse<ReadModel.ChangeFreeAdslPasswordResponse>
            {
                Body = new ReadModel.ChangeFreeAdslPasswordResponse()
            };
            var apiRequest = Helper.GetApiRequest();
            var connectivityReadModelInterface = new CONNECTIVITY_ModelInterface(UserContext);

            try
            {
                result.Body = connectivityReadModelInterface.SynchronizeFreeAdslPassword(request.Login, apiRequest.ClientIP, request.CompanyId);                
            }
            catch (Exception ex)
            {
                result.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_RADIUS_ADSLSYNCHRONIZATION_FAILED);
                result.ExceptionMessage = ex.ToString();
            }

            return result;
        }
    }
}