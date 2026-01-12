using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.WebApi.Controllers.ServiceContract
{
    public class ServiceContractController : ApiControllerBase
    {
        /////////// <summary>
        /////////// 
        /////////// </summary>
        /////////// <param name="currentPage"></param>
        /////////// <param name="pageSize"></param>
        /////////// <param name="customerCode"></param>
        /////////// <param name="categoryCode"></param>
        /////////// <param name="contractCode"></param>
        /////////// <param name="companyCode"></param>
        /////////// <param name="brandCode"></param>
        /////////// <param name="statusID"></param>
        /////////// <param name="description"></param>
        /////////// <param name="firstname"></param>
        /////////// <param name="lastname"></param>
        /////////// <param name="businessname"></param>
        /////////// <param name="username"></param>
        /////////// <param name="fiscalcode"></param>
        /////////// <param name="vatnumber"></param>
        /////////// <param name="countryCode"></param>
        /////////// <param name="orderCode"></param>
        /////////// <returns></returns>
        ////////public ApiResponse<GetContractsResult> GetContracts(
        ////////    string companyCode,
        ////////    int? currentPage = null, int? pageSize = null,
        ////////    string customerCode = null, string categoryCode = null, string contractCode = null, string brandCode = null, int? statusID = null, string description = null, string firstname = null, string lastname = null, string businessname = null, string username = null, string fiscalcode = null, string vatnumber = null, string countryCode = null, string orderCode = null)
        ////////{
        ////////    var response = new ApiResponse<GetContractsResult>() { Success = false };
        ////////    var apiRequest = Helper.GetApiRequest();
        ////////    if (apiRequest == null)
        ////////        return response;

        ////////    try
        ////////    {
        ////////        GetContractsResult result = new GetContractsResult();
        ////////        var readModel = new COMM_ReadModelInterface(UserContext);                

        ////////        var isOperatorOrAdmin = IsOperator || IsAdmin;

        ////////        if (!isOperatorOrAdmin)
        ////////        {
        ////////            customerCode = UserContext.SubjectCode;
        ////////        }

        ////////        result = readModel.GetContracts(customerCode, categoryCode, null, companyCode, brandCode, statusID, description, firstname, lastname, businessname, username, fiscalcode, vatnumber, countryCode, orderCode, "ContractID", "desc", currentPage, pageSize, false, contractCode);
        ////////        response.Success = true;
        ////////        response.Body = result;
        ////////    }
        ////////    catch (Exception e)
        ////////    {
        ////////        response = new ApiResponse<GetContractsResult>(MessageCodesServiceContract.ERR_CONTRACTS_GET_FAILED)
        ////////        {
        ////////            ExceptionMessage = e.ToString()
        ////////        };
        ////////    }

        ////////    return response;
        ////////}

        /////////// <summary>
        /////////// Gets contract details by given contract ID.
        /////////// </summary>        
        /////////// <param name="contractCode">The contract Code.</param>
        /////////// <returns>The contract.</returns>
        ////////public ApiResponse<ReadModel.Contract> GetContractDetails(string contractCode)
        ////////{
        ////////    var response = new ApiResponse<ReadModel.Contract>() { Success = false };
        ////////    var apiRequest = Helper.GetApiRequest();

        ////////    try
        ////////    {
        ////////        var readModel = new COMM_ReadModelInterface(UserContext);

                
        ////////        var contractInfo = readModel.GetContract(contractCode);
        ////////        if (contractInfo != null)
        ////////        {
        ////////            if (IsAdmin || IsOperator || UserContext.SubjectCode == contractInfo.CustomerCode)
        ////////            {
        ////////                response.Success = true;
        ////////                response.Body = new ReadModel.Contract(contractInfo)
        ////////                {
        ////////                    ContractElements = readModel.GetContractElements(contractCode),
        ////////                    Orders = readModel.GetContractOrders(contractCode)
        ////////                };
        ////////            }
        ////////            else
        ////////            {
        ////////                response.SetMessageCode(MessageCodesServiceContract.ERR_CONTRACT_NOT_EXIST_FOR_CUSTOMER.AddPar(contractCode));
        ////////            }
        ////////        }
        ////////        else
        ////////        {
        ////////            response.SetMessageCode(MessageCodesServiceContract.ERR_CONTRACT_NOT_EXIST.AddPar(contractCode));
        ////////        }
        ////////    }
        ////////    catch (Exception e)
        ////////    {
        ////////        response.SetMessageCode(MessageCodesServiceContract.ERR_CONTRACT_GET_FAILED);
        ////////        response.ExceptionMessage = e.ToString();
        ////////    }

        ////////    return response;
        ////////}


        /// <summary>
        /// Get Service Contracts for Admin Area
        /// </summary>
        /// <param name="companyCode"></param>
        /// <param name="brandCode"></param>
        /// <param name="contractCode"></param>
        /// <param name="username"></param>
        /// <param name="contractStatusID"></param>
        /// <param name="isProcessing"></param>
        /// <param name="firstName"></param>
        /// <param name="lastName"></param>
        /// <param name="businessName"></param>
        /// <param name="fiscalCode"></param>
        /// <param name="vatNumber"></param>
        /// <param name="countryCode"></param>
        /// <param name="onlyWithElementsWithStatusID"></param>
        /// <param name="activationDateUtcBegin"></param>
        /// <param name="activationDateUtcEnd"></param>
        /// <param name="renewalDateUtcBegin"></param>
        /// <param name="renewalDateUtcEnd"></param>
        /// <param name="expiresOnUtcBegin"></param>
        /// <param name="expiresOnUtcEnd"></param>
        /// <param name="deactivatedOnUtcBegin"></param>
        /// <param name="deactivatedOnUtcEnd"></param>
        /// <param name="sortBy"></param>
        /// <param name="sortMode"></param>
        /// <param name="currentPage"></param>
        /// <param name="pageSize"></param>
        /// <param name="countOnly"></param>
        /// <returns></returns>
        public ApiResponse<ReadModel.GetServiceContractsAdminResult> GetServiceContractsAdmin(            
            string companyCode = null, string brandCode = null,	string contractCode = null,
		    string username = null,	int? contractStatusID = null, bool? isProcessing = null,
		    string firstName = null, string lastName = null, string businessName = null,
		    string fiscalCode = null, string vatNumber = null, string countryCode = null,
		    string onlyWithElementsWithStatusID = null, 
            DateTime? activationDateUtcBegin = null, DateTime? activationDateUtcEnd = null,
		    DateTime? renewalDateUtcBegin = null, DateTime? renewalDateUtcEnd = null,
            DateTime? expiresOnUtcBegin = null, DateTime? expiresOnUtcEnd = null,
            DateTime? deactivatedOnUtcBegin = null, DateTime? deactivatedOnUtcEnd = null,
            string sortBy = null, string sortMode = null,
            int? currentPage = null, int? pageSize = null, bool? countOnly = null)
        {
            var response = new ApiResponse<ReadModel.GetServiceContractsAdminResult>() { Success = false };

            var apiRequest = Helper.GetApiRequest();
            if (apiRequest == null)
                return response;

            try
            {
                var readModel = new COMM_ReadModelInterface(UserContext);

                response.Body = readModel.GetServiceContractsAdmin(companyCode, brandCode, contractCode, username, contractStatusID, isProcessing,
                                                     firstName, lastName, businessName, fiscalCode, vatNumber, countryCode,
                                                     onlyWithElementsWithStatusID, activationDateUtcBegin, activationDateUtcEnd,
                                                     renewalDateUtcBegin, renewalDateUtcEnd,
                                                     expiresOnUtcBegin, expiresOnUtcEnd,
                                                     deactivatedOnUtcBegin, deactivatedOnUtcEnd,
                                                     sortBy, sortMode, currentPage, pageSize, countOnly);
                response.Success = true;                
            }
            catch (Exception e)
            {
                response = new ApiResponse<ReadModel.GetServiceContractsAdminResult>(MessageCodesServiceContract.ERR_CONTRACTS_GET_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return response;
        }



        public ApiResponse<ReadModel.ServiceContractDetailAdmin> GetServiceContractDetailsAdmin(
            string contractCode,bool includeCancelledContractElements=false)
        {
            var response = new ApiResponse<ReadModel.ServiceContractDetailAdmin>() { Success = false };

            var apiRequest = Helper.GetApiRequest();
            if (apiRequest == null)
                return response;

            try
            {
                var readModel = new COMM_ReadModelInterface(UserContext);

                response.Body = readModel.GetServiceContractDetailsAdmin(contractCode, includeCancelledContractElements);                
                response.Success = true;
            }
            catch (Exception e)
            {
                response = new ApiResponse<ReadModel.ServiceContractDetailAdmin>(MessageCodesServiceContract.ERR_CONTRACT_GET_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return response;
        }
       
        /// <summary>
        /// Modify Service Contract Status
        /// </summary>
        /// <param name="value">The ServiceContractElementStatus with id of element and new status</param>
        /// <returns></returns>
        public ApiResponse<bool> PutServiceContractElementStatusAdmin(DTO.ServiceContractElementStatus value) 
        {
            var response = new ApiResponse<bool>() { Success = false };

            try
            {
                var validator = new PutServiceContractElementStatusAdminValidator(this);
                validator.Validate(value);


                response = ExecuteWorkflow<DTO.ServiceContractElementStatus, bool>(value);
                
            }
            catch (Aruba.MessageBrokerSystem.Entities.WorkflowOperationException wex)
            {
                response.Success = false;
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }

            return response;
        }

        public ApiResponse<bool> PutServiceContractStatusAdmin(DTO.ServiceContractStatus value) 
        {
            var response = new ApiResponse<bool>() { Success = false };

            try
            {
                var validator = new PutServiceContractStatusAdminValidator(this);
                validator.Validate(value);


                response = ExecuteWorkflow<DTO.ServiceContractStatus, bool>(value);
                
            }
            catch (Aruba.MessageBrokerSystem.Entities.WorkflowOperationException wex)
            {
                response.Success = false;
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }

            return response;
        }

        public ApiResponse PostServiceContractNoteAdmin(DTO.ServiceContractNote contractNote)
        {
            ApiResponse<bool> result = new ApiResponse<bool>() { Success = false };

            try
            {
                result = ExecuteWorkflow<DTO.ServiceContractNote, bool>(contractNote);

            }
            catch (Aruba.MessageBrokerSystem.Entities.WorkflowOperationException wex)
            {
                result.Success = false;
                result.SetMessageCode(wex.MessageCode);
                result.ExceptionMessage = wex.SystemException.ToStringEx();
            }

            return result;
        }

        
    }
}