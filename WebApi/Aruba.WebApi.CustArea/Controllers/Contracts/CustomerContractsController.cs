using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.CustArea.Controllers.Invoices
{
    public class CustomerContractsController : ApiControllerBase
    {
        public ApiResponse<List<ReadModel.CustomerAreaContractConsensus>> GetCustomerContractConsensus(string languageIsoCode)
        {
            var response = new ApiResponse<List<ReadModel.CustomerAreaContractConsensus>>();

            try
            {
                LEGL_ReadModelInterface readModelInterface = new LEGL_ReadModelInterface(UserContext);
                var customerAreaGDPRServiceCode = ConfigurationManager.AppSettings.Get("CustomerAreaGDPRServiceCode").ToStringEx("CUST_AREA");
                var consensusList = ConfigurationManager.AppSettings.Get("ConsensusToHide");
                var consensusToHide = consensusList.Split(',');
                response.Body = readModelInterface.GetContractConsensusForCustomerArea(UserContext.IDAnagraficaTechnorail.Value, customerAreaGDPRServiceCode, languageIsoCode);
                var hideConsensus = response.Body.Where(x => consensusToHide.Contains(x.ContractTypeCode)).ToList();
                
                foreach(var c in hideConsensus)
                    response.Body.Remove(c);

                response.Success = true;
                return response;
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<ReadModel.CustomerAreaContractConsensus>>(MessageCodesCustomerContracts.ERR_CONTRACTS_GET_CONTRACTSCONSENSUS_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }
        }

        public ApiResponse PostSetCustomerContractConsensus(SetCustomerAreaGDPRContractsConsensusRequest request)
        {
            var response = new ApiResponse();

            try
            {
                foreach (var serviceContracts in request.Details.GroupBy(c => c.ServiceCode))
                {
                    var requestInternal = new InsertContractSignaturesRequest();
                    requestInternal.CustomerCode = UserContext.IDAnagraficaTechnorail.Value;
                    requestInternal.SetGDPRContractsConsensusRequest = new SetGDPRContractsConsensusRequest();
                    requestInternal.SetGDPRContractsConsensusRequest.IPAddress = request.IPAddress;
                    requestInternal.SetGDPRContractsConsensusRequest.Operator = UserContext.UserName;
                    requestInternal.SetGDPRContractsConsensusRequest.ReferenceId = UserContext.IDAnagraficaTechnorail.Value;
                    requestInternal.SetGDPRContractsConsensusRequest.ReferenceType = Business.DTO.Enums.GdprContractsConsensusReferenceType.CustomerId;
                    requestInternal.SetGDPRContractsConsensusRequest.ServiceCode = serviceContracts.Key;
                    requestInternal.SetGDPRContractsConsensusRequest.Details = serviceContracts.Select(sc => new GdprContractsConsensusDetail()
                    {
                        ChannelType = sc.ChannelType,
                        Consensus = sc.Consensus,
                        ContractId = sc.ContractId
                    }).ToList();

                    var workflowResponse = ExecuteWorkflowEx<InsertContractSignaturesRequest, List<ReadModel.LegalContractSignature>>(requestInternal, "Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFContract.WFInsertContractSignatures", false);
                }

                response.Success = true;
                return response;
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<ReadModel.CustomerAreaContractConsensus>>(MessageCodesCustomerContracts.ERR_CONTRACTS_POST_CONTRACTSCONSENSUS_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }
        }

        public ApiResponse<int> GetCustomerActiveServicesCount()
        {
            var response = new ApiResponse<int>();

            try
            {
                TECHNO_CUST_ReadModelInterface readModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
                response.Body = readModelInterface.GetCustomerActiveServiceCount(UserContext.IDAnagraficaTechnorail.Value);
                response.Success = true;
                return response;
            }
            catch (Exception ex)
            {
                return new ApiResponse<int>(MessageCodesCustomerContracts.ERR_CONTRACTS_GET_ACTIVESERVICECOUNT_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }
        }

        public ApiResponse<ReadModel.GdprContractSignature> GetGdprPrivacy(string languageIsoCode)
        {
            var response = new ApiResponse<ReadModel.GdprContractSignature>();
            var contract = new ReadModel.GdprContractSignature();
            try
            {
                LEGL_ReadModelInterface readModel = new LEGL_ReadModelInterface(UserContext); 
                var serviceCode = ConfigurationManager.AppSettings.Get("CustomerAreaGDPRServiceAccountCode").ToStringEx("ACCOUNT");
                var serviceType = ConfigurationManager.AppSettings.Get("CustomerAreaGDPRServiceAccountType").ToStringEx("T");
                contract = readModel.GetGdprPrivacyContract(languageIsoCode, serviceCode, serviceType);

                response.Body = contract;
                response.Success = true;
                return response;
            }
            catch (Exception ex)
            {
                return new ApiResponse<ReadModel.GdprContractSignature>(MessageCodesCustomerContracts.ERR_GET_GDPR_GET_PRIVACY_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }
        }

    }
}