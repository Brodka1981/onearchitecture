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
        public ApiResponse<List<PricingType>> GetPricingTypes()
        {
            var response = new ApiResponse<List<PricingType>>() { Success = false };

            var apiRequest = Helper.GetApiRequest();
            if (apiRequest == null)
                return response;

            try
            {
                var readModel = new COMM_ReadModelInterface(UserContext);

                response.Body = readModel.GetPricingTypes();

                response.Success = true;
            }
            catch (Exception e)
            {
                response = new ApiResponse<List<PricingType>>(MessageCodesPriceList.ERR_SALES_GETPRICINGTYPES_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return response;
        }
    }
}