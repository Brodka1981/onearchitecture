using Aruba.Interfaces.ReadModel;
using Aruba.Provisioning.Gateway;
using Aruba.Provisioning.Gateway.DTO;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Hosting.Controllers.DomainController
{
    public class DomainController : ApiControllerBase
    {
        public ApiResponse<ReadModel.DomainAvailabilityInfo> GetDomainAvailability(string domainName, string customerCode = null)
        {
            var response = new ApiResponse<ReadModel.DomainAvailabilityInfo> { Success = false };
            var domainEntity = new DTO.Domain(domainName);

            var validationResult = ValidateParameter(domainEntity);
            if (!validationResult.Success)
            {
                return new ApiResponse<ReadModel.DomainAvailabilityInfo>(validationResult);
            }

            var gateway = new ProvisioningGateway();
            ProvisioningResult<DomainAvailabilityResponse> result = null;
            try
            {
                result = gateway.CheckAvailability<string, DomainAvailabilityResponse>(UserContext.CompanyID, null, (int)ProvisioningType.Domain, new[] { new ProvisioningRequest<string> { Data = domainEntity.FullName } })[0];
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesDomain.ERR_DOMAIN_CHECK_AVAILABILITY_FAILED);
                response.ExceptionMessage = ex.ToString();
            }

            if (result != null)
            {
                if (result.Success)
                {
                    var data = result.Data;
                    response.Success = true;
                    response.Body = new ReadModel.DomainAvailabilityInfo
                    {
                        DomainName = data.DomainName,
                        IsAvailable = data.IsAvailable,
                        AlternateDomainNames = data.AlternateDomainNames
                    };
                }
                else
                {
                    var messageCode = MessageCodesDomain.ERR_DOMAIN_CHECK_AVAILABILITY_FAILED;
                    if (result.ErrorSource == ProvisioningResultErrorSource.WsDomains)
                    {
                        switch (result.ErrorCode)
                        {
                            case "1":
                                messageCode = MessageCodesDomain.ERR_DOMAIN_TLD_NOT_SUPPORTED.AddPar(domainEntity.TopLevelName);
                                break;
                            case "104":
                                messageCode = MessageCodesDomain.ERR_DOMAIN_DOUBLE_DASHES_NOT_ALLOWED;
                                break;
                            case "33204":
                                messageCode = MessageCodesSystem.ERR_SYS_SERVER_TEMPORAL_PROBLEM;
                                break;
                            default:
                                break;
                        }
                    }
                    response.SetMessageCode(messageCode);
                    response.ExceptionMessage = result.ErrorMessage;
                }
            }

            return response;
        }
    }
}