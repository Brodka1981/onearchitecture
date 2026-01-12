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
        public ApiResponse<GetPriceModifierRulesResult> GetPriceModifierRules(string priceListCode, string brandCode, string productOrProvisioningParameterTextFilter = null,
            int? currentPage = null, int? pageSize = null, string sortBy = null, string sortMode = null)
        {
            var response = new ApiResponse<GetPriceModifierRulesResult>() { Success = false };

            var apiRequest = Helper.GetApiRequest();
            if (apiRequest == null)
                return response;

            try
            {
                var readModel_COMM = new COMM_ReadModelInterface(UserContext);

                var customerUsername = default(string);
                if (this.IsCustomer)
                {
                    customerUsername = apiRequest.ContextUsername;
                }

                response.Body = readModel_COMM.GetPriceModifierRules(priceListCode, brandCode, productOrProvisioningParameterTextFilter,
                    currentPage, pageSize, sortBy, sortMode);

                response.Success = true;
            }
            catch (Exception e)
            {
                response = new ApiResponse<GetPriceModifierRulesResult>(MessageCodesPriceList.ERR_SALES_GETPRICEMODIFIERRULES_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return response;
        }
    }

}
