using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using ReadModel = Aruba.Business.ReadModel;
using DTO = Aruba.Business.DTO;
using System.Web.Http;
using Aruba.MessageBrokerSystem.Entities;
using System.Configuration;

namespace Aruba.WebApi.CustArea.Controllers.CommercialContract
{
    public class CustomerCommercialContractController : ApiControllerBase
    {
        public ApiResponse<ReadModel.CustomerCommercialContractsInfoResult> GetCommercialContracts(string login, int? pageSize = null, int? currentPage = null, string sortBy = null, string sortMode = null)
        {
            var response = new ApiResponse<ReadModel.CustomerCommercialContractsInfoResult>
            {
                Success = false
            };

            var apiRequest = Helper.GetApiRequest();

            if (apiRequest == null)
                return response;

            try
            {
                if (IsCustomer && (!string.IsNullOrEmpty(login) && login != UserContext.UserName))
                {
                    response.Body = new ReadModel.CustomerCommercialContractsInfoResult
                    {
                        CurrentPage = currentPage,
                        TotalRecord = 0,
                        CommercialContracts = new List<ReadModel.CustomerCommercialContractInfo>()
                    };
                }
                else
                {
                    var nextRenewCloudInDays = Convert.ToInt32(ConfigurationManager.AppSettings["CommContracts.AllowedNextRenewDays"]);
                    TECHNO_CUST_COMM_ReadModelInterface readModelInterface = new TECHNO_CUST_COMM_ReadModelInterface(UserContext);
                    response.Body = readModelInterface.GetCommercialContracts(login, nextRenewCloudInDays, pageSize, currentPage, sortBy, sortMode);
                    response.Success = true;
                }

            }
            catch (Exception ex)
            {
                return
                new ApiResponse<ReadModel.CustomerCommercialContractsInfoResult>(MessageCodesCustomerCommercialContract.ERR_CONTRACTS_GET_CONTRACTS_FAILED)
                {
                    ExceptionMessage = ex.ToString()
                };
            }
            return response;
        }

        public ApiResponse<ReadModel.CustomerCommercialContract> GetCommercialContract(int contractId)
        {
            var response = new ApiResponse<ReadModel.CustomerCommercialContract>();

            try
            {
                var readModel = new TECHNO_CUST_COMM_ReadModelInterface(UserContext);
                var nextRenewCloudInDays = Convert.ToInt32(ConfigurationManager.AppSettings["CommContracts.AllowedNextRenewDays"]);
                var result = readModel.GetCustomerCommercialContract(contractId, nextRenewCloudInDays, IsCustomer ? UserContext.IDLoginTechnorail : null);
                if (result == null)
                {
                    response.SetMessageCode(MessageCodesCommercialContracts.ERR_CONTRACTS_GET_CONTRACT_FAILED);
                }
                else
                {
                    response.Body = result;
                    response.Success = true;
                }
            }
            catch (Exception e)
            {
                response.SetMessageCode(MessageCodesCommercialContracts.ERR_CONTRACTS_GET_CONTRACT_FAILED);
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.ContractRenewResult> PostContractRenew([FromBody] DTO.ContractRenewPar value)
        {            
            return ExecuteWorkflow<DTO.ContractRenewPar, ReadModel.ContractRenewResult>(value, new PostContractRenewValidator(this));
        }

        public ApiResponse PutCommercialContractAutomaticRenewal([FromBody]DTO.CommercialContractAutomaticRenewal automaticRenewal)
        {
            var response = new ApiResponse() { Success = false };

            try
            {
                if (automaticRenewal == null || automaticRenewal.ContractId == null)
                {
                    throw new ArgumentNullException("Argument can't be null");
                }

                if (automaticRenewal.IsAutomaticRenewalEnabled)
                {
                    var custReadModel = new TECHNO_CUST_COMM_ReadModelInterface(UserContext);
                    if (!custReadModel.IsAutomaticRenewalEnable(automaticRenewal.ContractId))
                    {
                        throw new InvalidOperationException("Automatic renawal can't be changed");
                    }
                }

                var commReadModel = new TECHNO_COMM_ReadModelInterface(UserContext);

                var contract = commReadModel.GetCommercialContract(automaticRenewal.ContractId.Value);
                if (contract != null)
                {
                    if (!contract.IsEvaded)
                    {
                        throw new InvalidOperationException("Contract has to be evaded");
                    }
                    var workflowResponse = ExecuteWorkflow<DTO.CommercialContractAutomaticRenewal, bool>(automaticRenewal);
                    response.Success = workflowResponse.Success;
                    response.ResultCode = workflowResponse.ResultCode;
                    response.ResultMessage = workflowResponse.ResultMessage;
                    response.ExceptionMessage = workflowResponse.ExceptionMessage;
                }
                else
                {
                    response.SetMessageCode(MessageCodesCommercialContracts.ERR_CONTRACTS_CONTRACT_DOES_NOT_EXIST);
                }

            }
            catch (WorkflowOperationException wEx)
            {
                response.SetMessageCode(wEx.MessageCode);
                response.ExceptionMessage = wEx.ToString();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesCommercialContracts.ERR_CONTRACTS_UPDATECONTRACT_FAILED);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        public ApiResponse<List<ReadModel.CustomerCommercialContractServiceAssociatedService>> GetCommercialContractServiceAssociatedServices(int serviceId, int serviceTypeId)
        {
            ApiResponse<List<ReadModel.CustomerCommercialContractServiceAssociatedService>> response = new ApiResponse<List<ReadModel.CustomerCommercialContractServiceAssociatedService>> { Success = false };
            try
            {
                var commReadModel = new TECHNO_CUST_COMM_ReadModelInterface(UserContext);
                response.Body = commReadModel.GetCustomerCommercialContractServicesAssociatedServices(serviceId, serviceTypeId, UserContext.IDAnagraficaTechnorail);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesCommercialContracts.ERR_CONTRACTS_ASSOCIATEDSERVICES);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.CustomerCommercialContractCommunicationsInfoResult> GetContractCommunications(int commercialContractId, int? recipientType, int? status, int? currentPage = null, int? pageSize = null, string sortBy = null, string sortMode = null)
        {
            var response = new ApiResponse<ReadModel.CustomerCommercialContractCommunicationsInfoResult>();

            try
            {
                var technorailReadModel = new TECHNO_COMM_ReadModelInterface(UserContext);

                response.Body = technorailReadModel.GetCustomerCommercialContractCommunications(commercialContractId, recipientType, status, IsCustomer ? UserContext.IDLoginTechnorail : null, currentPage, pageSize, sortBy, sortMode);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesCommercialContracts.ERR_CONTRACTS_CONTRACTCOMMUNICATIONS);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.CustomerCommercialContractCommunicationDetailsInfo> GetContractCommunication(int communicationId)
        {
            var response = new ApiResponse<ReadModel.CustomerCommercialContractCommunicationDetailsInfo>();

            try
            {
                var technorailReadModel = new TECHNO_COMM_ReadModelInterface(UserContext);

                response.Body = technorailReadModel.GetCustomerCommercialContractCommunication(communicationId, IsCustomer ? UserContext.IDLoginTechnorail : null);
                response.Success = true;

            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesCommercialContracts.ERR_CONTRACTS_CONTRACTCOMMUNICATION);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.CustomerFlexCommercialContractsResult> GetFlexibleCommercialContracts(int? pageSize = null, int? currentPage = null, string sortBy = null, string sortMode = null)
        {
            var response = new ApiResponse<ReadModel.CustomerFlexCommercialContractsResult>();
                        
            try
            {          
                TECHNO_CUST_COMM_ReadModelInterface readModelInterface = new TECHNO_CUST_COMM_ReadModelInterface(UserContext);
                response.Body = readModelInterface.GetCustomerFlexibleCommercialContracts(UserContext.UserName, pageSize, currentPage, sortBy, sortMode);
                response.Success = true;             

            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesCommercialContracts.ERR_CONTRACTS_GET_FLEXCONTRACTS_FAILED);
                response.ExceptionMessage = ex.ToString();
            }
            return response;
        }

        public ApiResponse<ReadModel.CustomerFlexCommercialContractDetail> GetFlexibleCommercialContract(int contractId)
        {
            var response = new ApiResponse<ReadModel.CustomerFlexCommercialContractDetail>();

            try
            {
                var readModel = new TECHNO_CUST_COMM_ReadModelInterface(UserContext);
                response.Body = readModel.GetCustomerFlexibleCommercialContract(contractId, IsCustomer ? UserContext.IDLoginTechnorail : null);              
                response.Success = true;                
            }
            catch (UnauthorizedAccessException ex)
            {
                return new ApiResponse<ReadModel.CustomerFlexCommercialContractDetail>(MessageCodeAuth.ACCESS_FORBIDDEN)
                {
                    ExceptionMessage = ex.ToString(),
                };
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception e)
            {
                response.SetMessageCode(MessageCodesCommercialContracts.ERR_CONTRACTS_GET_FLEXCONTRACT_FAILED);
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.CustomerFlexCommercialContractProductSheetsResult> GetFlexibleCommercialContractProductSheets(string langCode, int? pageSize = null, int? currentPage = null, string sortBy = null, string sortMode = null, string nameDocument = null)
        {
            var response = new ApiResponse<ReadModel.CustomerFlexCommercialContractProductSheetsResult>();

            try
            {
                TECHNO_CUST_COMM_ReadModelInterface readModelInterface = new TECHNO_CUST_COMM_ReadModelInterface(UserContext);
                response.Body = readModelInterface.GetFlexibleCommercialContractProductSheets(langCode, pageSize, currentPage, sortBy, sortMode, nameDocument);
                response.Success = true;

            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesCommercialContracts.ERR_CONTRACTS_PRODUCTSHEETS_FAILED);
                response.ExceptionMessage = ex.ToString();
            }
            return response;
        }

        public ApiResponse<ReadModel.CustomerFlexCommercialContractProductSheetContent> GetFlexibleCommercialContractProductSheetContent(string fileName, string objectId)
        {
            var response = new ApiResponse<ReadModel.CustomerFlexCommercialContractProductSheetContent>();

            try
            {
                TECHNO_CUST_COMM_ReadModelInterface readModelInterface = new TECHNO_CUST_COMM_ReadModelInterface(UserContext);
                response.Body = readModelInterface.GetFlexibleCommercialContractProductSheetContent(fileName, objectId);
                response.Success = true;

            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesCommercialContracts.ERR_CONTRACTS_PRODUCTSHEETSCONTENT_FAILED);
                response.ExceptionMessage = ex.ToString();
            }
            return response;
        }

        public ApiResponse<ReadModel.CustomerCommercialContractDocuments> GetCustomerCommercialContractDocuments(int contractId)
        {
            var response = new ApiResponse<ReadModel.CustomerCommercialContractDocuments>();

            try
            {
                TECHNO_CUST_COMM_ReadModelInterface readModelInterface = new TECHNO_CUST_COMM_ReadModelInterface(UserContext);
                response.Body = readModelInterface.GetCommercialContractDocuments(contractId);
                response.Success = true;

            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesCommercialContracts.ERR_CONTRACTS_DOCUMENTS_FAILED);
                response.ExceptionMessage = ex.ToString();
            }
            return response;
        }
    }
}