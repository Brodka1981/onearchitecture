using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.WebApi.Controllers.Pec
{
    public class PecController : ApiControllerBase
    {
        public ApiResponse<ReadModel.PECMailboxInfo> GetPECMailboxAvailability(string mailboxName)
        {
            var response = new ApiResponse<ReadModel.PECMailboxInfo> { Success = false };

            var request = Helper.GetApiRequest();

            try
            {
                var readModel = new SERV_ReadModelInterface(request.CompanyID);
                var pECMailboxAvailability = readModel.GetPECMailboxAvailability(mailboxName);

                response.Body = pECMailboxAvailability;
                response.Success = true;
            }
            catch (Exception ex)
            {
                return new ApiResponse<ReadModel.PECMailboxInfo>(MessageCodesPec.ERR_PEC_CHECK_PECMAILBOX_AVAILABILITY_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }

            return response;
        }

        public ApiResponse<ReadModel.CertifiedDomainInfoResult> GetDomains(int customerID, string domainName, bool? certifiedOnly = false, 
            int? currentPage = null, int? pageSize = null)
        {
            var response = new ApiResponse<ReadModel.CertifiedDomainInfoResult> { Success = false };

            var request = Helper.GetApiRequest();

            try
            {
                var readModel = new SERV_ReadModelInterface(request.CompanyID);
                var domains = readModel.GetDomains(customerID, domainName, certifiedOnly, currentPage, pageSize);

                response.Body = domains;
                response.Success = true;
            }
            catch (Exception ex)
            {
                return new ApiResponse<ReadModel.CertifiedDomainInfoResult>(MessageCodesPec.ERR_PEC_GET_DOMAINS_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }

            return response;
        }
    }
}
