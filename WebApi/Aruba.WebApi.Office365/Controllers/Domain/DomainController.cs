using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Web.Http;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Office365.Controllers.Domain
{
    public class DomainController : ApiControllerBase
    {
        public ApiResponse<bool> GetDomainBelongsToLogin(string domainName, string login)
        {
            var response = new ApiResponse<bool>() { Success = false };

            try
            {
                var technorailInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
                var domainLoginMatch = technorailInterface.CheckDomainLoginMatch(domainName, login);

                response.Body = domainLoginMatch;
                response.Success = true;
            }
            catch (Exception e)
            {
                response = new ApiResponse<bool>(MessageCodesOffice365.ERR_GET_OFFICE365DOMAIN_GETDOMAINBELONGSTOLOGIN)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return response;
        }

        public ApiResponse<bool> GetBelongsToAruba(string domainName)
        {
            var response = new ApiResponse<bool>() { Success = false };

            try
            {
                var serviceManager = new ServiceReferences.ServiceManager();
                using (var domainProvider = serviceManager.GetDomainProviderService())
                {
                    var result = domainProvider.BelongsToAruba(domainName);
                    result.CheckSuccess();
                    
                    response.Body = result.Value;
                    response.Success = true;
                }
            }
            catch (Exception e)
            {
                response = new ApiResponse<bool>(MessageCodesOffice365.ERR_GET_OFFICE365DOMAIN_BELONGSTOARUBA)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return response;
        }

        [HttpPut]
        public ApiResponse<bool> PutServiceDomain(DTO.ChangeServiceDomain serviceDomain)
        {
            var response = new ApiResponse<bool>() { Success = false };

            try
            {
                response = ExecuteWorkflowEx<DTO.ChangeServiceDomain, bool>(serviceDomain, "Aruba.Workflow.Office365", "Aruba.Workflow.Office365.Management.WFChangeOffice365Domain", false, new PutServiceDomainValidator(this));
            }
            catch (Exception ex)
            {
                response = new ApiResponse<bool>(MessageCodesOffice365.ERR_PUT_SERVICE_DOMAIN_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }

            return response;
        }

        [HttpGet]
        public ApiResponse<bool> IsDomainUseExternalDns([FromUri] string domainName)
        {
            var response = new ApiResponse<bool>() { Success = false };

            try
            {
                COMM_ReadModelInterface commReadModel = new COMM_ReadModelInterface(UserContext);
                response.Body = commReadModel.IsDomainUseExternalDns(domainName);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response = new ApiResponse<bool>(MessageCodesOffice365.ERR_IS_DOMAIN_USE_EXTERNAL_DNS_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }

            return response;
        }
    }
}
