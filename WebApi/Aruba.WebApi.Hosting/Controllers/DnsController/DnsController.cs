////////using System;
////////using System.Collections.Generic;
////////using System.Linq;
////////using System.Net;
////////using System.Net.Http;
////////using System.Web.Http;
////////using Aruba.Workflow.WebApi.Common.Controllers.Base;
////////using Aruba.Workflow.WebApi.Entities;
////////using ReadModel = Aruba.Business.ReadModel;
////////using Aruba.Interfaces.ReadModel;

////////namespace Aruba.WebApi.Hosting.Controllers.DnsController
////////{
////////    public class DnsController : ApiControllerBase
////////    {
////////        public ApiResponse<List<ReadModel.DnsInfo>> GetAuthoritativeDns(int companyID, int? brandID)
////////        {
////////            var response = new ApiResponse<List<ReadModel.DnsInfo>> {Success = false};

////////            try
////////            {
////////                var readModelIterface = new COMM_ReadModelInterface(UserContext);

////////                if (IsCustomer && !brandID.HasValue)
////////                {
////////                    return
////////                        new ApiResponse<List<ReadModel.DnsInfo>>(MessageCodesDns.ERR_DNS_GETAUTHORITATIVEDNS_FAILED_BRANDID_IS_MANDATORY_FOR_CUSTOMER)
////////                        {
////////                            Success = false
////////                        };
////////                }

////////                // WORK IN PROGRESS - temp for code refactory
////////                string companyCode = new CUST_ReadModelInterface(UserContext).GetCompanyCodeById(companyID);
////////                string brandCode = brandID.HasValue? readModelIterface.GetBrandCodeFromId(brandID.Value) : null;

////////                if ((brandID.HasValue && readModelIterface.IsCompanyAndBrandMatching(companyCode, brandCode)) || !brandID.HasValue)
////////                {
////////                    response = GetDnsInfo(companyID, brandID);
////////                }
////////                else
////////                {
////////                    return new ApiResponse<List<ReadModel.DnsInfo>>(MessageCodesDns.ERR_DNS_GETAUTHORITATIVEDNS_FAILED_BRAND_AND_COMPANY_NOT_MATCH)
////////                    {
////////                        Success = false
////////                    };
////////                }

////////                response.Success = true;
////////            }
////////            catch (Exception ex)
////////            {
////////                return new ApiResponse<List<ReadModel.DnsInfo>>(MessageCodesDns.ERR_DNS_GETAUTHORITATIVEDNS_FAILED)
////////                {
////////                    ExceptionMessage = ex.ToString()
////////                };
////////            }

////////            return response;
////////        }

////////        ////////private ApiResponse<List<ReadModel.DnsInfo>> GetDnsInfo(int companyID, int? brandID)
////////        ////////{
////////        ////////    var servReadModelInterface = new SERV_ReadModelInterface(UserContext);

////////        ////////    return new ApiResponse<List<ReadModel.DnsInfo>>
////////        ////////    {
////////        ////////        Body = servReadModelInterface.GetDnsInfo(companyID, brandID),
////////        ////////        Success = true
////////        ////////    };
////////        ////////}
////////    }
////////}
