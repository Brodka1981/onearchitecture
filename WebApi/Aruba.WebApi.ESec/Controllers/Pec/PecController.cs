//////using System;
//////using System.Linq;
//////using Aruba.Interfaces.ReadModel;
//////using Aruba.Provisioning.Gateway.DTO;
//////using Aruba.Workflow.WebApi.Common.Controllers.Base;
//////using Aruba.Workflow.WebApi.Entities;
//////using ReadModel = Aruba.Business.ReadModel;
//////using DTO = Aruba.Business.DTO;
//////using Aruba.Provisioning.Gateway;

//////namespace Aruba.WebApi.ESecurity.Controllers.Pec
//////{
//////    public class PecController : ApiControllerBase
//////    {
//////        public ApiResponse<bool> GetDomainCertifiability(string domainName, string customerCode = null)
//////        {
//////            var response = new ApiResponse<bool> { Success = false };

//////            var request = Helper.GetApiRequest();

//////            var domainEntity = new DTO.Domain(domainName.Trim());

//////            var validationResult = ValidateParameter(domainEntity);
//////            if (!validationResult.Success)
//////            {
//////                return new ApiResponse<bool>(validationResult);
//////            }

//////            try
//////            {
//////                var readModel = new SERV_ReadModelInterface(UserContext);
//////                var domainCertifiability = readModel.GetDomainCertifiability(domainEntity.SecondLevelName, domainEntity.TopLevelName);
//////                if (domainCertifiability)
//////                {
//////                    var gateway = new ProvisioningGateway();
//////                    var result = gateway.CheckAvailability<string, bool>(UserContext.CompanyID, null,
//////                        (int)ProvisioningType.PECDomainCertification, new[] { new ProvisioningRequest<string> { Data = domainEntity.FullName } })[0];

//////                    if (!result.Success)
//////                    {
//////                        return new ApiResponse<bool>(MessageCodesPec.ERR_PEC_GET_DOMAIN_CERTIFIABILITY_FAILED)
//////                        {
//////                            ExceptionMessage = result.ErrorMessage
//////                        };
//////                    }

//////                    domainCertifiability = result.Data;
//////                }

//////                response.Body = domainCertifiability;
//////                response.Success = true;
//////            }
//////            catch (Exception ex)
//////            {
//////                response.SetMessageCode(MessageCodesPec.ERR_PEC_GET_DOMAIN_CERTIFIABILITY_FAILED);
//////                response.ExceptionMessage = ex.ToString();
//////            }

//////            return response;
//////        }

//////        //public ApiResponse<bool> GetPECMailboxAvailability(string mailboxName)
//////        //{
//////        //    mailboxName = mailboxName.ToLowerInvariant();

//////        //    var response = new ApiResponse<bool> { Success = false };

//////        //    var request = Helper.GetApiRequest();

//////        //    var mailboxNameEntity = new DTO.Mailbox(mailboxName.Trim());

//////        //    var validationResult = ValidateParameter(mailboxNameEntity);
//////        //    if (!validationResult.Success)
//////        //    {
//////        //        return new ApiResponse<bool>(validationResult);
//////        //    }

//////        //    try
//////        //    {
//////        //        var readModel = new SERV_ReadModelInterface(UserContext);
//////        //        var pECMailboxAvailability = readModel.GetPECMailboxAvailability(mailboxNameEntity.MailboxName);

//////        //        if (pECMailboxAvailability)
//////        //        {
//////        //            var gateway = new ProvisioningGateway();
//////        //            var result = gateway.CheckAvailability<string, bool>(UserContext.CompanyID, null,
//////        //                (int)ProvisioningType.PECMailbox, new[] { new ProvisioningRequest<string> { Data = mailboxNameEntity.MailboxName } })[0];

//////        //            if (!result.Success)
//////        //            {
//////        //                return new ApiResponse<bool>(MessageCodesPec.ERR_PEC_GET_PECMAILBOX_AVAILABILITY_FAILED)
//////        //                {
//////        //                    ExceptionMessage = result.ErrorMessage
//////        //                };
//////        //            }

//////        //            pECMailboxAvailability = result.Data;
//////        //        }

//////        //        response.Body = pECMailboxAvailability;
//////        //        response.Success = true;
//////        //    }
//////        //    catch (Exception ex)
//////        //    {
//////        //        return new ApiResponse<bool>(MessageCodesPec.ERR_PEC_GET_PECMAILBOX_AVAILABILITY_FAILED)
//////        //        {
//////        //            ExceptionMessage = ex.ToString()
//////        //        };
//////        //    }

//////        //    return response;
//////        //}

//////        public ApiResponse<ReadModel.CertifiedDomainInfoResult> GetDomains(string customerCode, bool? certifiedOnly = false, int? currentPage = null, int? pageSize = null)
//////        {
//////            var response = new ApiResponse<ReadModel.CertifiedDomainInfoResult> { Success = false };

//////            var request = Helper.GetApiRequest();

//////            try
//////            {
//////                var isOperatorOrAdmin = IsOperator || IsAdmin;

//////                if (IsCustomer)
//////                {
//////                    if (string.IsNullOrEmpty(customerCode))
//////                        customerCode = UserContext.SubjectCode;
//////                    else
//////                    {
//////                        if (customerCode != UserContext.SubjectCode)
//////                        {
//////                            return new ApiResponse<ReadModel.CertifiedDomainInfoResult>(MessageCodeOwnerData.ERR_OWNER_DATA_AUTH_ERROR);
//////                        }
//////                    }
//////                }

//////                var readModel = new SERV_ReadModelInterface(UserContext);
//////                var domains = readModel.GetDomains(customerCode, certifiedOnly, currentPage, pageSize);

//////                response.Body = domains;
//////                response.Success = true;
//////            }
//////            catch (Exception ex)
//////            {
//////                return new ApiResponse<ReadModel.CertifiedDomainInfoResult>(MessageCodesPec.ERR_PEC_GET_DOMAINS_FAILED)
//////                {
//////                    ExceptionMessage = ex.ToString()
//////                };
//////            }

//////            return response;
//////        }
//////    }
//////}