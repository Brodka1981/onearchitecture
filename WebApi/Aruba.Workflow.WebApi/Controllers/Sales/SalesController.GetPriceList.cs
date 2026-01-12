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
        public ApiResponse<PriceList> GetPriceList(string priceListCode, string brandCode, string productTextFilter = null,
            int? priceListElementsCurrentPage = null, int? priceListElementsPageSize = null, string priceListElementsSortBy = null, string priceListElementsSortMode = null)
        {
            var response = new ApiResponse<PriceList>() { Success = false };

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

                response.Body = readModel_COMM.GetPriceList(priceListCode, brandCode, customerUsername, productTextFilter,
                    true, priceListElementsCurrentPage, priceListElementsPageSize, priceListElementsSortBy, priceListElementsSortMode);

                var readModel_CUST = new CUST_ReadModelInterface(UserContext);

                if (!this.IsCustomer)
                {
                    response.Body.PriceListCustomers = readModel_CUST.GetCustomers(false, "", "", 1, int.MaxValue, null, null,
                       brandCode, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null,
                       response.Body.PriceListCode).Customers;
                }

                response.Success = true;
            }
            catch (Exception e)
            {
                response = new ApiResponse<PriceList>(MessageCodesPriceList.ERR_SALES_GETPRICELIST_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return response;
        }

    }

}
