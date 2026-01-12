using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;

namespace Aruba.WebApi.Cloud.Controllers.SalesArea
{
    public class SalesAreaController : ApiControllerBase
    {
        [HttpGet]
        public ApiResponse<List<Business.ReadModel.SalesArea>> GetSalesAreas()
        {
            var response = new ApiResponse<List<Business.ReadModel.SalesArea>> { Success = false }; ;

            try
            {
                var readModel = new TECHNO_CLOUD_ReadModelInterface(UserContext);
                List<Business.ReadModel.SalesArea> salesAreas = readModel.GetSalesAreas();

                response.Body = salesAreas;

                response.Success = true;
            }
            catch (Exception ex)
            {
                response = new ApiResponse<List<Business.ReadModel.SalesArea>>(MessageCodesCustomer.ERR_SALESAREA_GET_SALESAREAS)
                {
                    ExceptionMessage = ex.ToString()
                };
            }

            return response;

        }
    }
}
