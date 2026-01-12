using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.GDPRService;
using Aruba.ServiceReferences.PrivacyService;
using Aruba.ServiceReferences.Provisioning;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Common.Controllers.Validators;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web.Http;
using GdprContractSignature = Aruba.Business.DTO.GdprContractSignature;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.WebApi.Controllers.Contract
{
    public class ContractController : ApiControllerBase
    {

        public ApiResponse<List<ReadModel.GdprContractSignature>> GetGdprLegalContracts(
            string serviceCode, 
            SubjectLegalType? subjectTypeId = null,
            string countryCode = null,
            string languageIsoCode = null)
        {
            var response = new ApiResponse<List<ReadModel.GdprContractSignature>>() { Success = false };
            var request = Helper.GetApiRequest();
            var contracts = new List<ReadModel.GdprContractSignature>();

            try
            {
                var readModel = new LEGL_ReadModelInterface(UserContext);

                if(IsCustomer && UserContext.IDLoginTechnorail.HasValue && UserContext.IDAnagraficaTechnorail.HasValue)
                {
                    contracts = readModel.GetGdprLegalContractsForCustomer(languageIsoCode, serviceCode, UserContext.IDLoginTechnorail.Value, UserContext.IDAnagraficaTechnorail.Value.ToString());
                }
                else
                {
                    contracts = readModel.GetGdprLegalContracts(languageIsoCode, serviceCode, subjectTypeId, countryCode);
                }                
            }
            catch (Exception e)
            {
                return new ApiResponse<List<ReadModel.GdprContractSignature>>(MessageCodesContract.ERR_GET_GDPR_LEGAL_CONTRACTS_FETCH_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }
            response.Body = contracts;
            response.Success = true;
            return response;
        }

        /// <summary>
        /// Get legal contracts for the Operations and Company passed
        /// </summary>
        /// <param name="CompanyCode">CompanyCode to search</param>
        /// <param name="Operations">Comma-separated list of operations</param>
        /// <returns></returns>
        public ApiResponse<List<ReadModel.LegalContract>> GetLegalContractsForOperations(string CompanyCode, string Operations=null)
        {
            var response = new ApiResponse<List<ReadModel.LegalContract>>() { Success = false };
            var request = Helper.GetApiRequest();
            var contracts = new List<ReadModel.LegalContract>();
            var operations = Operations.Split(',').ToList();

            try
            {
                var readModel = new LEGL_ReadModelInterface(UserContext);
                contracts = readModel.GetLegalContractsForOperations(CompanyCode, operations);

                if (operations.Contains("Customer.Put") && !readModel.IsMigratedCloudWithoutSignLogin(UserContext.IDLoginTechnorail.Value))
                {
                    contracts = null;
                }

            }
            catch (Exception e)
            {
                return new ApiResponse<List<ReadModel.LegalContract>>(MessageCodesContract.ERR_CONTRACT_LEGAL_FETCH_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }
            response.Body = contracts;
            response.Success = true;
            return response;
        }

        /// <summary>
        /// Get legal contracts for the Products and Company passed
        /// </summary>
        /// <param name="CompanyCode">CompanyCode to search</param>
        /// <param name="ProductCodes">Comma-separated list of products</param>
        /// <returns></returns>
        public ApiResponse<List<ReadModel.LegalContract>> GetLegalContractsForProducts(string CompanyCode, string ProductCodes = null)
        {
            var response = new ApiResponse<List<ReadModel.LegalContract>>() { Success = false };
            var request = Helper.GetApiRequest();
            var contracts = new List<ReadModel.LegalContract>();
            var products = ProductCodes.Split(',').ToList();
            try
            {
                var readModel = new LEGL_ReadModelInterface(UserContext);
                contracts = readModel.GetLegalContractsForProducts(CompanyCode, products);
            }
            catch (Exception e)
            {
                return new ApiResponse<List<ReadModel.LegalContract>>(MessageCodesContract.ERR_CONTRACT_LEGAL_FETCH_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }
            response.Body = contracts;
            response.Success = true;
            return response;
        }

        /// <summary>
        /// Get all Legal Contracts associated to signatureEmail
        /// </summary>
        /// <param name="companyCode">CompanyCode to search</param>
        /// <param name="signatureEmail">SignatureEmail to search</param>
        /// <returns></returns>
        public ApiResponse<List<ReadModel.LegalContractSignature>> GetLegalContractSignaturesAdmin(string companyCode, string signatureEmail)
        {
            PrivacySoapClient privacyService = null;
            var response = new ApiResponse<List<ReadModel.LegalContractSignature>>() { Success = false };
            var request = Helper.GetApiRequest();
            var contractSignatures = new List<ReadModel.LegalContractSignature>();
            try
            {
                var readModel = new LEGL_ReadModelInterface(UserContext);
                contractSignatures = readModel.GetLegalContractSignatures(companyCode, signatureEmail);

                //If not exist a Approval Contract -> search in PrivateApi
                if (!contractSignatures.Any(c => c.ContractCode == Common.Config.PrivacyContractCode.ToUpper()))
                {
                    try {
                        var serviceManager = new ServiceManager();
                        privacyService = serviceManager.GetPrivacyService();
                        var hasApproval = privacyService.HasApproval(signatureEmail);
                        if (hasApproval.Success)
                        {
                            if (hasApproval.Value != 2)
                            {
                                var isSigned = hasApproval.Value == 1 ? true : false;
                                
                                contractSignatures.Add(new ReadModel.LegalContractSignature()
                                {
                                    CustomerCode = null,
                                    IsSigned = isSigned,
                                    SignatureEmail = signatureEmail,
                                    SignedOnUtc = DateTime.MinValue,
                                    Version = 1,
                                    ContractCode = Common.Config.PrivacyContractCode.ToUpper()
                                });
                            }
                        }
                    }
                    catch { }

                }

            }
            catch (Exception e)
            {
                return new ApiResponse<List<ReadModel.LegalContractSignature>>(MessageCodesContract.ERR_CONTRACT_LEGAL_FETCH_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }
            response.Body = contractSignatures;
            response.Success = true;
            return response;
        }

		 public ApiResponse<List<ReadModel.LegalContractSignatureLogin>> GetLegalContractSignaturesOfUser()
        {
            var response = new ApiResponse<List<ReadModel.LegalContractSignatureLogin>>() { Success = false };

            try
            {
                var readModel = new LEGL_ReadModelInterface(UserContext);
                var contractSignatures = readModel.GetLegalContractSignaturesByIdLogin(UserContext.IDLoginTechnorail.Value);
                response.Body = contractSignatures;
                response.Success = true;
            }
            catch (Exception e)
            {
                return new ApiResponse<List<ReadModel.LegalContractSignatureLogin>>(MessageCodesContract.ERR_CONTRACT_LEGAL_FETCH_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return response;

        }

        public ApiResponse<ReadModel.LegalNullWorkflowResult> CCInsertContractSignatures(
            string ReferenceId, string ReferenceType,
            string Operator,
            string IPAddress,
            string ServiceCode,
            string LanguageIsoCode,
            List<GdprContractSignature> GdprContractSignatures
            )
        {
            CustomerGdprParameter gdprParam = new CustomerGdprParameter()
            {
                ReferenceId = ReferenceId,
                ReferenceType = ReferenceType,
                Operator = Operator,
                IPAddress = IPAddress,
                ServiceCode = ServiceCode,
                LanguageIsoCode = LanguageIsoCode,
                GdprContractSignatures = GdprContractSignatures
           };

            var response = new ApiResponse<ReadModel.LegalNullWorkflowResult>(){ Body = new ReadModel.LegalNullWorkflowResult() , Success = false };
            int idAnagrafica = Convert.ToInt32(gdprParam.ReferenceId);
            var techno_readModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
            ReadModel.CustomerInfoContactData customerInfo = techno_readModelInterface.GetAnagraficaDetails(idAnagrafica);
            string customerLogin = techno_readModelInterface.GetLoginsByIdAnagrafica(idAnagrafica).FirstOrDefault();
            int customerLoginID = techno_readModelInterface.GetLoginFromAnagrafica(customerLogin).Value;

            CustomerInternal cs = new CustomerInternal();

            if (gdprParam.ReferenceId != null && gdprParam.GdprContractSignatures != null)
            {
                GdprParameters leglParam = new GdprParameters()
                {
                   GdprContractsRequestParameters=new GdprContractsRequestParameters(){
                       LanguageIsoCode=gdprParam.LanguageIsoCode,
                       SubjectLegalType=customerInfo.SubjectLegalTypeID== (int)SubjectLegalType.Individual ? SubjectLegalType.Individual: SubjectLegalType.Other,
                       ServiceCode=gdprParam.ServiceCode
                       },
                    GdprContractSignatures =gdprParam.GdprContractSignatures
                };
                var legl_ModelInterface = new LEGL_ModelInterface(UserContext);
                var legalContractSignatures = legl_ModelInterface.MapGdprContractSignaturesToLegalContractSignatures(leglParam);

                var request = new InsertContractSignaturesRequest()
                {
                    CustomerCode = idAnagrafica, // idanagrafica
                };

                request.SetGDPRContractsConsensusRequest = new SetGDPRContractsConsensusRequest()
                {
                    IPAddress = gdprParam.IPAddress,
                    ServiceCode = gdprParam.ServiceCode,
                    Details = gdprParam
                        .GdprContractSignatures
                        .Select(c => new GdprContractsConsensusDetail()
                        {
                            Consensus = c.IsSigned,
                            ContractId = c.ContractId,
                            ChannelType = c.ChannelType,
                        }).ToList(),
                    Operator = gdprParam.Operator == null ? UserContext.UserName : gdprParam.Operator,
                    ReferenceId = idAnagrafica,
                    ReferenceType = GdprContractsConsensusReferenceType.CustomerId,
                };


                legalContractSignatures.ForEach(x => request
                    .LegalContractSignatures
                    .Add(
                        new LegalContractSignatureInternal
                        {
                            ContractCode = x.ContractCode,
                            CustomerCode = gdprParam.ReferenceId,
                            IsSigned = x.IsSigned,
                            SignatureEmail = customerInfo.Email,
                            SignatureIPAddress = gdprParam.IPAddress,
                            SignatureName = customerInfo.SubjectLegalTypeID == (int)SubjectLegalType.Company_Business || customerInfo.SubjectLegalTypeID == (int)SubjectLegalType.IndividualBusiness ?
                               customerInfo.BusinessName :
                               string.Format("{0} {1}", customerInfo.FirstName, customerInfo.LastName),
                            SignedOnUTC = DateTime.UtcNow,
                            Operations = new List<string>() { "Customer.Post" },
                            Language = x.Language,
                            Version = x.Version,
                            IdAnagraficaTechnorail = idAnagrafica,
                            IdLoginTechnorail = customerLoginID
                        }
                    ));

                try
                {

                    var workflowResponse = ExecuteWorkflow<InsertContractSignaturesRequest, List<ReadModel.LegalContractSignature>>(request);
                    response.Body = new ReadModel.LegalNullWorkflowResult();
                    response.Success = workflowResponse.Success;
                    if (!workflowResponse.Success)
                    {
                        response.ResultCode = workflowResponse.ResultCode;
                        response.ExceptionMessage = workflowResponse.ExceptionMessage;
                    }

                }
                catch (WorkflowOperationException wex)
                {
                    response.Success = false;
                    response.SetMessageCode(wex.MessageCode);
                    response.ExceptionMessage = wex.SystemException.ToStringEx();
                }



           
            }

            return response;

        }

        public ApiResponse<bool> UnsubscribeContracts([FromBody] Business.DTO.UnsubscribeContractsRequest unsubscribeContractsRequest)
        {
            var readModelInterface = new CUST_ReadModelInterface(UserContext);
            var readModelGdpr = new GDPR_ReadModelInterface(UserContext);
            ServiceManager sm = new ServiceManager();
            var gDPRService = sm.GetGDPRService();

            var result = new ApiResponse<bool>();

            int? IdAnagrafica = readModelInterface.GetAnagraficaByIdAnagraficaHashed(unsubscribeContractsRequest.IDAnagraficaHashed);
            if(IdAnagrafica != null)
            {
                ConsensusGivenInput requestDto = new ConsensusGivenInput()
                {
                    referenceType = ContractsConsensusReferenceType.CustomerId,
                    idRiferimento = IdAnagrafica.Value,
                    codiceInformativa = unsubscribeContractsRequest.CodiceTipoInformativa
                };
                List<ContractConsensusGiven> gDPRConsensiDatiList = gDPRService.GetConsensiDati(requestDto).Value.ToList();


                var request = new InsertContractSignaturesRequest()
                {
                    CustomerCode = IdAnagrafica.Value,
                };

                var customerAreaGDPRServiceCode = ConfigurationManager.AppSettings.Get("CustomerAreaGDPRServiceCode");
                request.SetGDPRContractsConsensusRequest = new SetGDPRContractsConsensusRequest()
                {
                    IPAddress = unsubscribeContractsRequest.IPAddress,
                    ServiceCode = customerAreaGDPRServiceCode,
                    Details = new List<GdprContractsConsensusDetail>(),
                    Operator = ConfigurationManager.AppSettings.Get("Unsubscribe"),
                    ReferenceId = IdAnagrafica.Value,
                    ReferenceType = GdprContractsConsensusReferenceType.CustomerId,
                };
                foreach (var p in gDPRConsensiDatiList)
                {
                    GdprContractsConsensusDetail gdprContractsConsensusDetail = new GdprContractsConsensusDetail();
                    gdprContractsConsensusDetail.Consensus = false;
                    gdprContractsConsensusDetail.ChannelType = (GdprContractsConsensusChannelType)p.ChannelType;
                    gdprContractsConsensusDetail.ContractId = p.ContractId;
                    request.SetGDPRContractsConsensusRequest.Details.Add(gdprContractsConsensusDetail);
                }


                try
                {
                    var workflowResponse = ExecuteWorkflow<InsertContractSignaturesRequest, List<ReadModel.LegalContractSignature>>(request);
                    result.Body = true;
                    result.Success = workflowResponse.Success;
                    if (!workflowResponse.Success)
                    {
                        result.ResultCode = workflowResponse.ResultCode;
                        result.ExceptionMessage = workflowResponse.ExceptionMessage;
                    }

                }
                catch (WorkflowOperationException wex)
                {
                    result.Success = false;
                    result.SetMessageCode(wex.MessageCode);
                    result.ExceptionMessage = wex.SystemException.ToStringEx();
                }
                return result;
            }
            result.Body = false;
            result.Success = false;

            return result;

        }
    }
}