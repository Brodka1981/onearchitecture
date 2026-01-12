using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Aruba.Business.ReadModel.COMM;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;

namespace Aruba.Workflow.WebApi.Controllers.Sales
{
    public partial class SalesController : ApiControllerBase
    {
        public ApiResponse<List<PeriodType>> GetPeriodTypes()
        {
            var response = new ApiResponse<List<PeriodType>>() { Success = false };

            var apiRequest = Helper.GetApiRequest();
            if (apiRequest == null)
                return response;

            try
            {
                var readModel = new COMM_ReadModelInterface(UserContext);

                response.Body = readModel.GetPeriodTypes();

                response.Success = true;
            }
            catch (Exception e)
            {
                response = new ApiResponse<List<PeriodType>>(MessageCodesPriceList.ERR_SALES_GETPERIODTYPES_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return response;
        }
    }
}