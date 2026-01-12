using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Common.Controllers.Validators;
using Aruba.Workflow.WebApi.Entities;
using System.Configuration;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.WebApi.Controllers.Geography
{
    //FIX PostValidator
    public class GeographyController : ApiControllerBase
    {
        /// <summary>
        /// Gets countries and related data.
        /// </summary>
        /// <param name="isoCodes">The country ISO codes to use as filter (comma-separated, optional).</param>
        /// <param name="includeChildren">true to include children items.</param>
        /// <param name="forceReload">true to force to reload cache.</param>
        /// <returns>The countries.</returns>
        public ApiResponse<ReadModel.Country[]> GetCountries(string isoCodes, bool includeChildren, bool forceReload = false)
        {
            var response = new ApiResponse<ReadModel.Country[]>() { Success = false };
            var countries = new List<ReadModel.Country>();
            var apiRequest = Helper.GetApiRequest();
            try
            {
                var readModel = new CUST_ReadModelInterface(UserContext);
                countries = readModel.GetCountries(isoCodes, includeChildren, forceReload);
            }
            catch (Exception e)
            {
                return new ApiResponse<ReadModel.Country[]>(MessageCodesGeography.ERR_GEOGRAPHY_COUNTRIES_FETCH_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }
            response.Body = countries.ToArray();
            response.Success = true;
            return response;
        }

        /// <summary>
        /// Updates a country.
        /// </summary>
        /// <param name="city">The city to update.</param>
        /// <returns></returns>
        [HttpPost]
        public ApiResponse<ReadModel.City> PutCity([FromBody]DTO.ModifiedCity city)
        {
            return ExecuteWorkflow<DTO.ModifiedCity, ReadModel.City>(city);
        }

        [HttpPost]
        public ApiResponse<ReadModel.City> PostCity([FromBody]DTO.NewCity city)
        {
            return ExecuteWorkflow<DTO.NewCity, ReadModel.City>(city);
        }
    }
}
