using System;
using System.Configuration;
using System.Collections.Generic;
using System.Data.Linq;
using System.Linq;
using System.Web.Http;

using Aruba.Business.ReadModel;
using Aruba.Business.Entities.Mapping.Customer;

using Aruba.Interfaces.Common;
using Aruba.Interfaces.ReadModel;
using Aruba.Interfaces.Model;

using Aruba.MessageBrokerSystem.Entities;

using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;


namespace Aruba.Workflow.WebApi.Controllers.Sales
{
    public partial class SalesController : ApiControllerBase
    {
        public ApiResponse<GetPriceListsResult> GetPriceLists(string companyCode, string brandCode = null, string name = null,
            int? currencyID = null, string customerCode = null, string customerUsername = null, int? currentPage = null, int? pageSize = null, 
            string sortBy = null, string sortMode = null)
        {
            var response = new ApiResponse<GetPriceListsResult>() { Success = false };

            var apiRequest = Helper.GetApiRequest();
            if (apiRequest == null)
                return response;
            
            try
            {
                var readModel = new COMM_ReadModelInterface(UserContext);

                response.Body = readModel.GetPriceLists(companyCode, brandCode, name, currencyID, customerCode, customerUsername, currentPage, pageSize, sortBy, sortMode);

                response.Success = true;
            }
            catch (Exception e)
            {
                response = new ApiResponse<GetPriceListsResult>(MessageCodesPriceList.ERR_SALES_GETPRICELISTS_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return response;
        }
    }

}
