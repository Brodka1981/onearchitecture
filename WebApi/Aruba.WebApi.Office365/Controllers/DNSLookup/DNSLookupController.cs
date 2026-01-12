using Aruba.Provisioning.Gateway.DNSLookup;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;

namespace Aruba.WebApi.Office365.Controllers.DNSLookup
{
    public class DNSLookupController : ApiControllerBase
    {
        /// <summary>
        /// Domain DNS Lookup.
        /// </summary>
        /// <param name="hostName"></param>
        /// <returns>true if domain exists on DNS, false otherwise</returns>
        public ApiResponse<bool> Get(string hostName)
        {
            var response = new ApiResponse<bool>
            {
                Success = false
            };

            try
            {
                string output;
                if (LookupService.CheckDomainExist(hostName, out output))
                {
                    response.Body = true;
                }
                else
                {
                    response.Body = false;
                }
                response.Success = true;
            }
            catch (Exception ex)
            {
                return new ApiResponse<bool>(MessageCodesDns.ERR_DNSLOOKUP_GET_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }

            return response;
        }
    }
}
