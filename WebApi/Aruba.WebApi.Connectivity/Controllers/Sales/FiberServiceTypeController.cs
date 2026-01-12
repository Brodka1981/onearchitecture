using Aruba.Interfaces.ReadModel;
using Aruba.WebApi.Connectivity.Controllers.Sales.Validators;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Web.Http;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Connectivity.Controllers.Sales
{
    public class FiberServiceTypeController : ApiControllerBase
    {
        public ApiResponse<List<ReadModel.FiberServiceTypeChangeLog>> GetChangeLog(int serviceId)
        {
            var response = new ApiResponse<List<ReadModel.FiberServiceTypeChangeLog>>();

            try
            {
                var deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

                response.Body = deliveryReadModelInterface.GetFiberServiceTypeChangeLog(serviceId);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesConnectivity.ERR_CONNECTIVITY_GETFIBERTYPECHANGELOG_OPERATIONFAILURE);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        [HttpPost]
        public ApiResponse<ReadModel.ChangeFiberTypeResult> ChangeType([FromBody] DTO.ChangeFiberTypeRequest request)
        {
            return ExecuteWorkflow<DTO.ChangeFiberTypeRequest, ReadModel.ChangeFiberTypeResult>(request, new ChangeTypeValidator(this));
        }
    }
}