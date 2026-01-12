using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Web.Http;
using Aruba.Config;
using Aruba.Config.Entities;
using Aruba.Interfaces.Helpers.SysIntConnector;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Operator.Controllers.CommercialContract.Validators;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using Newtonsoft.Json;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Operator.Controllers.CommercialContract
{
    public class CommercialContractController : ApiControllerBase
    {
        public ApiResponse<ReadModel.CommercialContractInfoResult> GetCommercialContracts(string partitaIva = null, string companyName = null, string login = null, string cloudLogin = null,
            string contractCode = null, DateTime? contractDateFrom = null, DateTime? contractDateTo = null, int? orderId = null, DateTime? orderDateFrom = null,
            DateTime? orderDateTo = null, DateTime? invoicingCycleFrom = null, DateTime? invoicingCycleTo = null, int? contractStatusId = null,
            string contractEvasionStatusIds = null, bool? isInvoicingDepartmentOK = null, bool? isExpired = null, bool? isDraft = null, string multiorderId = null,
            string contractContentTypeIds = null, bool? isDeprovisioned = null, int? salesOperatorAddressId = null, bool? isFlexible = null, int? currentPage = null, int? pageSize = null,
            string sortBy = null, string sortMode = null)
        {
            var response = new ApiResponse<ReadModel.CommercialContractInfoResult>();

            try
            {
                var readModel = new TECHNO_COMM_ReadModelInterface(UserContext);
                response.Body = readModel.GetCommercialContracts(partitaIva, companyName, login, cloudLogin, contractCode, contractDateFrom, contractDateTo, orderId, orderDateFrom,
                    orderDateTo, invoicingCycleFrom, invoicingCycleTo, contractStatusId, contractEvasionStatusIds, isInvoicingDepartmentOK, isExpired, isDraft, multiorderId,
                    contractContentTypeIds, isDeprovisioned, salesOperatorAddressId, isFlexible, currentPage, pageSize, sortBy, sortMode);
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_CONTRACTS_GET_CONTRACTS_FAILED, e));
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }
        public ApiResponse<ReadModel.CommercialContractCloudInfoResult> GetCommercialContractsCloud(string login = null, string cloudLogin = null, bool? isFlexible = null,
           int? currentPage = null, int? pageSize = null,string sortBy = null, string sortMode = null)
        {
            var response = new ApiResponse<ReadModel.CommercialContractCloudInfoResult>();

            try
            {
                var readModel = new TECHNO_COMM_ReadModelInterface(UserContext);
                response.Body = readModel.GetCommercialContractsCloud(login, cloudLogin, isFlexible, currentPage, pageSize, sortBy, sortMode);
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_CONTRACTS_GET_CONTRACTS_CLOUD_FAILED, e));
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }
        public ApiResponse<ReadModel.CommercialContractDistinctCloudArticlesInfoResult> GetCommercialContractDistinctCloudArticlesByLogin(string login = null)
        {
            var response = new ApiResponse<ReadModel.CommercialContractDistinctCloudArticlesInfoResult>();
            try {
                var readModel = new TECHNO_COMM_ReadModelInterface(UserContext);
                response.Body = readModel.GetCommercialContractDistinctCloudArticlesByLogin(login);
                response.Success = true;
            }
            catch (Exception e)
            {

                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_CONTRACTS_GET_CONTRACT_DISTINCT_CLOUD_ARTICLES_BYLOGIN_FAILED, e));
                response.ExceptionMessage = e.ToString();
            }
            return response;
        }
        public ApiResponse<List<ReadModel.CommercialContractServiceMetadataDefinition>> GetCommercialContractMetadataConfiguration(int serverType, int serviceArticleID)
        {
            var response = new ApiResponse<List<ReadModel.CommercialContractServiceMetadataDefinition>>();

            var technoReadModel = new TECHNO_COMM_ReadModelInterface(UserContext);
            try
            {
                response.Body = technoReadModel.GetCommercialContractServiceMetadataDefinitions(serverType, serviceArticleID);
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_CONTRACTS_GET_SERVICES_FAILED, e));
                response.ExceptionMessage = e.ToString();
            }
            return response;            
        }
        public ApiResponse<ReadModel.CommercialContractDetails> GetCommercialContract(int contractId)
        {
            var response = new ApiResponse<ReadModel.CommercialContractDetails>();

            try
            {
                var contract = DetailHelper.Create(UserContext).GetContract(contractId);
                if (contract != null)
                {
                    response.Body = contract;
                    response.Success = true;
                }
                else
                {
                    response.SetMessageCode(MessageCodesCommercialContracts.ERR_CONTRACTS_CONTRACT_DOES_NOT_EXIST);
                }
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception e)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_CONTRACTS_GET_CONTRACT_FAILED, e));
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.CommercialContractEvasionDetails> GetCommercialContractEvasion(int contractId, int? versionId = null)
        {
            var response = new ApiResponse<ReadModel.CommercialContractEvasionDetails>();

            try
            {
                var contract = DetailHelper.Create(UserContext).GetEvasion(contractId, versionId);
                if (contract != null)
                {
                    response.Body = contract;
                    response.Success = true;
                }
                else
                {
                    response.SetMessageCode(MessageCodesCommercialContracts.ERR_CONTRACTS_CONTRACTEVASION_DOES_NOT_EXIST);
                }
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception e)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CONTRACTEVASIONINFO_EXCEPTION, e));
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.CommercialContractInvoicingDetails> GetCommercialContractInvoicingDetails(int contractId, int? versionId = null)
        {
            var response = new ApiResponse<ReadModel.CommercialContractInvoicingDetails>();

            try
            {
                var contract = DetailHelper.Create(UserContext).GetInvoicing(contractId, versionId);
                if (contract != null)
                {
                    response.Body = contract;
                    response.Success = true;
                }
                else
                {
                    response.SetMessageCode(MessageCodesCommercialContracts.ERR_CONTRACTS_CONTRACTINVOICING_DOES_NOT_EXIST);
                }
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception e)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_CONTRACTS_GET_CONTRACTINVOICING_FAILED, e));
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        public ApiResponse<List<ReadModel.CommercialContractArticleInfo>> GetArticles(int? categoryId = null, int? subcategoryId = null, string description = null)
        {
            var response = new ApiResponse<List<ReadModel.CommercialContractArticleInfo>>();

            try
            {
                var readModel = new TECHNO_COMM_ReadModelInterface(UserContext);
                response.Body = readModel.GetCommercialContractArticles(categoryId, subcategoryId, description);
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_CONTRACTS_GET_ARTICLES_FAILED, e));
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        public ApiResponse<List<ReadModel.CommercialContractServiceInfo>> GetServices(int? serverTypeId = null, string description = null)
        {
            var response = new ApiResponse<List<ReadModel.CommercialContractServiceInfo>>();

            try
            {
                ReadModel.CommercialContractServiceType? serverType = null;
                if (serverTypeId.HasValue)
                {
                    serverType = (ReadModel.CommercialContractServiceType)serverTypeId;
                }

                var readModel = new TECHNO_COMM_ReadModelInterface(UserContext);
                response.Body = readModel.GetCommercialContractServiceArticles(serverType, description);
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_CONTRACTS_GET_SERVICES_FAILED, e));
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.CommercialContractSearchLookup> GetSearchLookup()
        {
            var response = new ApiResponse<ReadModel.CommercialContractSearchLookup>();

            try
            {
                var readModel = new TECHNO_COMM_ReadModelInterface(UserContext);
                response.Body = new ReadModel.CommercialContractSearchLookup
                {
                    ContractStatuses = readModel.GetCommercialContractStatuses(),
                    ContractEvasionStatuses = readModel.GetCommercialContractEvasionStatuses(),
                    OperatorAddresses = readModel.GetCommercialContractOperatorsAddresses()
                };
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_CONTRACTS_GET_SEARCH_LOOKUP, e));
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.CommercialContractInvoicingLookup> GetInvoicingLookup()
        {
            var response = new ApiResponse<ReadModel.CommercialContractInvoicingLookup>();

            try
            {
                var readModel = new TECHNO_COMM_ReadModelInterface(UserContext);
                response.Body = new ReadModel.CommercialContractInvoicingLookup
                {
                    ContractStatuses = readModel.GetCommercialContractStatuses(),
                };
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_CONTRACTS_GET_INVOICING_LOOKUP, e));
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.CommercialContractEvasionLookup> GetEvasionLookup()
        {
            var response = new ApiResponse<ReadModel.CommercialContractEvasionLookup>();

            try
            {
                var readModel = new TECHNO_COMM_ReadModelInterface(UserContext);
                response.Body = new ReadModel.CommercialContractEvasionLookup
                {
                    ContractStatuses = readModel.GetCommercialContractStatuses(),
                    ContractServiceTypes = readModel.GetCommercialContractServiceTypes(),
                    ContractServiceMetadataDefinitions = readModel.GetCommercialContractServiceMetadataDefinitions()
                };
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_CONTRACTS_GET_EVASION_LOOKUP, e));
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        public ApiResponse<List<ReadModel.InitialServerConfigurationInfo>> GetInitialServerConfiguration(int serviceType, int technorailServerArticleID)
        {
            var response = new ApiResponse<List<ReadModel.InitialServerConfigurationInfo>>();

            try
            {
                var commReadModel = new COMM_ReadModelInterface(UserContext);
                var technoReadModel = new TECHNO_COMM_ReadModelInterface(UserContext);

                var initialConfiguration = commReadModel.GetInitialServerConfiguration(technorailServerArticleID);
                var masterServiceArticles = technoReadModel.GetCommercialContractMasterServiceArticleIds();

                foreach (var initialServerConfiguration in initialConfiguration)
                {
                    initialServerConfiguration.IsMasterServiceArticle = (masterServiceArticles.ContainsKey(serviceType) && initialServerConfiguration.ArticleID.HasValue)
                        ? masterServiceArticles[serviceType].Contains(initialServerConfiguration.ArticleID.Value)
                        : false;
                }

                response.Body = initialConfiguration;
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_CONTRACTS_GET_SERVER_INITIAL_CONFIGURATION_FAILED, e));
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        public ApiResponse<int> PostDuplicateCommercialContract([FromBody]DTO.DuplicateContractRequest contract)
        {
            return ExecuteWorkflow<DTO.DuplicateContractRequest, int>(contract, new PostDuplicateCommercialContractValidator(this));
        }

        public ApiResponse<ReadModel.CommercialContract> PostCommercialContract([FromBody]DTO.CommercialContract contract)
        {
            return ExecuteWorkflow<DTO.CommercialContract, ReadModel.CommercialContract>(contract, new PostCommercialContractValidator(this));
        }

        public ApiResponse<ReadModel.CommercialContract> PutCommercialContract([FromBody]DTO.CommercialContractUpdate contract)
        {
            return ExecuteWorkflow<DTO.CommercialContractUpdate, ReadModel.CommercialContract>(contract, new PutCommercialContractValidator(this));
        }
        public ApiResponse<ReadModel.CommercialContract> PutCommercialContractFlexible([FromBody]DTO.CommercialContractUpdate contract)
        {
            return ExecuteWorkflow<DTO.CommercialContractUpdate, ReadModel.CommercialContract>(contract);
        }
        public ApiResponse<ReadModel.CommercialContractNullWorkflowResult> DeleteCommercialContract([FromUri]DTO.DeleteContractRequest request)
        {
            return ExecuteWorkflow<DTO.DeleteContractRequest, ReadModel.CommercialContractNullWorkflowResult>(request, new DeleteCommercialContractValidator(this));
        }

        
        public ApiResponse<ReadModel.CommercialContractAttachmentAndNoteInfo> PutCommercialContractAttachmentAndNote([FromBody]DTO.CommercialContractAttachmentAndNote contract)
        {
            return ExecuteWorkflow<DTO.CommercialContractAttachmentAndNote, ReadModel.CommercialContractAttachmentAndNoteInfo>(contract);
        }

        public ApiResponse<bool> PutCommercialContractStatus([FromBody]DTO.ChangeContractStatusRequest contract)
        {
            return ExecuteWorkflow<DTO.ChangeContractStatusRequest, bool>(contract);
        }

        public ApiResponse<ReadModel.CommercialContractAttachment> GetAttachmentFile(int attachmentId)
        {
            var response = new ApiResponse<ReadModel.CommercialContractAttachment>();

            try
            {
                var technorailReadModel = new TECHNO_COMM_ReadModelInterface(UserContext);

                var attachment = technorailReadModel.GetCommercialContractAttachmentInfo(attachmentId);
                if (attachment == null)
                {
                    throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_ATTACHMENT_DATANOTFOUND);
                }

                var filePath = Path.Combine(ConfigurationManager.AppSettings["ContractAttachmentsStoragePath"], attachment.InternalFilename);
                if (!File.Exists(filePath))
                {
                    throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_ATTACHMENT_FILENOTFOUND);
                }

                var content = File.ReadAllBytes(filePath);

                response.Body = new ReadModel.CommercialContractAttachment
                {
                    Content = content,
                    Filename = attachment.Filename
                };

                response.Success = true;
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception e)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_CONTRACTS_DOWNLOAD_ATTACHMENT_FILE_FAILED, e));
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        public ApiResponse<Guid> PostAttachmentFile(ReadModel.CommercialContractAttachment attachment)
        {
            var response = new ApiResponse<Guid>();

            try
            {
                var path = ConfigurationManager.AppSettings["ContractAttachmentsTempStoragePath"];
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }

                var attachmentId = Guid.NewGuid();
                File.WriteAllBytes(Path.Combine(path, attachmentId.ToString()), attachment.Content);

                response.Body = attachmentId;
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_CONTRACTS_UPLOAD_ATTACHMENT_FILE_FAILED, e));
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.CommercialContractEditorLookup> GetEditorLookup()
        {
            var response = new ApiResponse<ReadModel.CommercialContractEditorLookup>();

            try
            {
                var technoReadModel = new TECHNO_COMM_ReadModelInterface(UserContext);

                response.Body = new ReadModel.CommercialContractEditorLookup
                {
                    MasterServiceArticleRules = technoReadModel.GetCommercialContractMasterServiceArticleIds(),
                    DiscountArticleRules = technoReadModel.GetCommercialContractDiscountArticleIds(),
                    BillingTypes = technoReadModel.GetCommercialContractBillingTypes(),
                    PaymentTerms = technoReadModel.GetCommercialContractPaymentTerms(),
                    Categories = technoReadModel.GetCommercialContractCategories(),
                    Subcategories = technoReadModel.GetCommercialContractSubcategories(),
                    ServiceArticleValidationRules = technoReadModel.GetCommercialContractServiceArticleValidationRules(),
                    ServiceArticleCompatibilityRule = technoReadModel.GetCommercialContractServiceArticleCompatibilityRules(),
                    ContractEvasionStatuses = technoReadModel.GetCommercialContractEvasionStatuses(),
                    ContractStatuses = technoReadModel.GetCommercialContractStatuses(),
                    ContractServiceTypes = technoReadModel.GetCommercialContractServiceTypes(),
                    AccountingCodes = technoReadModel.GetCommercialContractAccountingCodes(),
                    OperatorAddresses = technoReadModel.GetCommercialContractOperatorsAddresses(),
                    ContractServiceMetadataDefinitions = technoReadModel.GetCommercialContractServiceMetadataDefinitions()
                };

                response.Success = true;
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception e)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_CONTRACTS_GET_EDITOR_LOOKUP, e));
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.CommercialContractItemSubstitutionLookup> GetItemSubstitutionLookup()
        {
            var response = new ApiResponse<ReadModel.CommercialContractItemSubstitutionLookup>();

            try
            {
                var technoReadModel = new TECHNO_COMM_ReadModelInterface(UserContext);

                response.Body = new ReadModel.CommercialContractItemSubstitutionLookup
                {
                    Categories = technoReadModel.GetCommercialContractCategories(),
                    Subcategories = technoReadModel.GetCommercialContractSubcategories(),
                    ServiceArticleCompatibilityRule = technoReadModel.GetCommercialContractServiceArticleCompatibilityRules()
                };
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_CONTRACTS_GET_ITEMSUBSTITUTION_LOOKUP, e));
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.CommercialContractMultiOrderInfoResult> GetMultiOrders(int commercialContractId, DateTime? dateMigrationToSAP = null,  int? currentPage = null, int? pageSize = null, string sortBy = null, string sortMode = null)
        {
            var response = new ApiResponse<ReadModel.CommercialContractMultiOrderInfoResult>();

            try
            {
                var technorailReadModel = new TECHNO_COMM_ReadModelInterface(UserContext);

                response.Body = technorailReadModel.GetCommercialContractMultiOrders(commercialContractId, dateMigrationToSAP, currentPage, pageSize, sortBy, sortMode);
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_CONTRACTS_GET_MULTI_ORDERS, e));
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.CommercialContractOrdersResult> PostGenerateCommercialContractOrders([FromBody] DTO.CommercialContractToProcess value)
        {
            return ExecuteWorkflow<DTO.CommercialContractToProcess, ReadModel.CommercialContractOrdersResult>(value);
        }

        public ApiResponse<ReadModel.CommercialContractAssignServiceResourcesResult> PostAssignServiceResources([FromBody]DTO.CommercialContractServiceAssignedResources assignedResources)
        {
            var response = new ApiResponse<ReadModel.CommercialContractAssignServiceResourcesResult>();

            try
            {
                var validator = new CommercialContractEvasionValidator(UserContext);
                var validationResult = validator.ValidateResourceAssignements(assignedResources);

                if (validationResult.IsSuccess)
                {
                    var workflowResponse = ExecuteWorkflow<DTO.CommercialContractServiceAssignedResources, bool>(assignedResources);
                    response = new ApiResponse<ReadModel.CommercialContractAssignServiceResourcesResult>(workflowResponse);
                    response.Body = new ReadModel.CommercialContractAssignServiceResourcesResult
                    {
                        IsSuccess = workflowResponse.Success
                    };
                }
                else
                {
                    response.Success = true;
                    response.Body = validationResult;
                }
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_RESOURCESASSIGN_EXCEPTION, ex));
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.CommercialContractEvasionResult> PostContractEvasion([FromBody] DTO.CommercialContractEvasion contract)
        {
            var response = new ApiResponse<ReadModel.CommercialContractEvasionResult>();
            var serializedContract = JsonSerializer.ObjectToString<DTO.CommercialContractEvasion>(contract);

            if (contract.ServiceItemsToEvade == null)
            {
                contract.ServiceItemsToEvade = new List<DTO.ServiceItemToEvade>();
            }

            try
            {
                bool preEvasionSuccess = true;
                if (contract.ServiceItemSubstitutions != null && contract.ServiceItemSubstitutions.ServiceItemsToSubstitute != null && contract.ServiceItemSubstitutions.ServiceItemsToSubstitute.Count > 0)
                {
                    var substitutionResponse = ExecuteWorkflowEx<DTO.ServiceItemSubstitutions, bool>(contract.ServiceItemSubstitutions, "Aruba.Workflow.Operator", "Aruba.Workflow.Operator.WFSubstituteServiceItemArticle", false);
                    response = new ApiResponse<ReadModel.CommercialContractEvasionResult>(substitutionResponse);
                    response.Body = new ReadModel.CommercialContractEvasionResult();
                    preEvasionSuccess = substitutionResponse.Success;
                }

                if (preEvasionSuccess)
                {
                    var validator = new CommercialContractEvasionValidator(UserContext);
                    var validationResult = validator.ValidateEvasion(contract);

                    if (validationResult.IsSuccess)
                    {
                        var workflowResponse = ExecuteWorkflow<DTO.CommercialContractEvasion, bool>(contract);
                        response = new ApiResponse<ReadModel.CommercialContractEvasionResult>(workflowResponse);
                        response.Body = new ReadModel.CommercialContractEvasionResult { IsSuccess = workflowResponse.Success };
                    }
                    else
                    {
                        response.Success = true;
                        response.Body = validationResult;
                    }
                }
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CONTRACTEVASION_EXCEPTION, ex));
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        public ApiResponse<bool> PostContractServiceMetadata([FromBody]DTO.CommercialContractServiceMetadataCollection serviceMetadata)
        {
            return ExecuteWorkflow<DTO.CommercialContractServiceMetadataCollection, bool>(serviceMetadata, new PostContractServiceMetadataValidator(this));
        }

        public ApiResponse<ReadModel.ContractRenewResult> PostContractRenew([FromBody] DTO.ContractRenewPar value)
        {
            return ExecuteWorkflow<DTO.ContractRenewPar, ReadModel.ContractRenewResult>(value);
        }

        public ApiResponse<ReadModel.CommercialContractOrderDetail> GetOrderDetail(int orderId)
        {
            var response = new ApiResponse<ReadModel.CommercialContractOrderDetail>();

            try
            {
                var readModel = new TECHNO_COMM_ReadModelInterface(UserContext);
                response.Body = readModel.GetCommercialContractOrderDetail(orderId);
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_CONTRACTS_GET_ORDER_DETAIL_FAILED, e));
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        public ApiResponse<bool> PostCancelContractMultiorder([FromBody] DTO.MultiorderCommercialContracts value)
        {
            return ExecuteWorkflow<DTO.MultiorderCommercialContracts, bool>(value);
        }

        public ApiResponse<List<ReadModel.CommercialContractAssignedResource>> GetAssignedServices(int serviceId)
        {
            var response = new ApiResponse<List<ReadModel.CommercialContractAssignedResource>>();

            try
            {
                var readModel = new TECHNO_COMM_ReadModelInterface(UserContext);
                response.Body = readModel.GetCommercialContractAssignedServices(serviceId);
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_CONTRACTS_GET_ASSIGNED_SERVICES_FAILED, e));
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.CommercialContractVisionDetails> GetCommercialContractVision(int contractId, int versionId)
        {
            var response = new ApiResponse<ReadModel.CommercialContractVisionDetails>();

            try
            {
                var contract = DetailHelper.Create(UserContext).GetVision(contractId, versionId);
                if (contract != null)
                {
                    response.Body = contract;
                    response.Success = true;
                }
                else
                {
                    response.SetMessageCode(MessageCodesCommercialContracts.ERR_CONTRACTS_CONTRACTVISION_DOES_NOT_EXIST);
                }
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception e)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_CONTRACTS_GET_CONTRACTVISION_FAILED, e));
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        public ApiResponse<bool> PostImportIntranetOperators()
        {
            return ExecuteWorkflow<int, bool>(0);
        }

        public ApiResponse<List<ReadModel.CommContractsOperatorsAddressesInfo>> GetOperatorAddresses()
        {
            var response = new ApiResponse<List<ReadModel.CommContractsOperatorsAddressesInfo>>();

            try
            {
                var readModel = new TECHNO_COMM_ReadModelInterface(UserContext);

                response.Body = readModel.GetCommercialContractOperatorsAddresses();
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_OPERATORADDRESSINFO_EXCEPTION, e));
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.CommercialContractNullWorkflowResult> PostOperatorAddress([FromBody]DTO.CommercialContractOperatorAddressInfo operatorInfo)
        {
            return ExecuteWorkflow<DTO.CommercialContractOperatorAddressInfo, ReadModel.CommercialContractNullWorkflowResult>(operatorInfo, new PostOperatorAddressValidator(this));
        }

        public ApiResponse<ReadModel.CommercialContractNullWorkflowResult> PutOperatorAddress([FromBody]DTO.CommercialContractOperatorAddressInfo operatorInfo)
        {
            return ExecuteWorkflow<DTO.CommercialContractOperatorAddressInfo, ReadModel.CommercialContractNullWorkflowResult>(operatorInfo, new PutOperatorAddressValidator(this));
        }

        public ApiResponse<ReadModel.CommercialContractNullWorkflowResult> DeleteOperatorAddress([FromUri] int operatorAddressId)
        {
            return ExecuteWorkflow<DTO.DeleteOperatorAddressRequest, ReadModel.CommercialContractNullWorkflowResult>(new DTO.DeleteOperatorAddressRequest() { OperatorAddressId = operatorAddressId }, new DeleteOperatorAddressValidator(this));
        }


        public ApiResponse<List<ReadModel.CommercialContractResource>> GetContractsResourcesCloudExpired()
        {
            var response = new ApiResponse<List<ReadModel.CommercialContractResource>>();

            try
            {

                var readModel = new TECHNO_COMM_ReadModelInterface(UserContext);
                response.Body = readModel.GetCommercialContractResourcesCloudExpired();
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_CONTRACTS_GET_CONTRACTS_RESOURCES_CLOUD_FAILED, e));
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        public ApiResponse<List<ReadModel.CommercialContractExpiredContract>> GetExpiredContracts()
        {
            var response = new ApiResponse<List<ReadModel.CommercialContractExpiredContract>>();

            try
            {
                var readModel = new TECHNO_COMM_ReadModelInterface(UserContext);
                response.Body = readModel.GetCommercialContractsExpired();
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_EXPIREDCONTRACTSINFO_EXCEPTION, ex));
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        public ApiResponse<List<ReadModel.CommercialContractExpiredResource>> GetExpiredResources()
        {
            var response = new ApiResponse<List<ReadModel.CommercialContractExpiredResource>>();

            try
            {
                var readModel = new TECHNO_COMM_ReadModelInterface(UserContext);
                response.Body = readModel.GetCommercialContractExpiredResources();
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_EXPIREDRESOURCESINFO_EXCEPTION, ex));
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        public ApiResponse<List<ReadModel.CommercialContractExpiredContractService>> GetServicesFromExpiredContract(int contractId)
        {
            var response = new ApiResponse<List<ReadModel.CommercialContractExpiredContractService>>();

            try
            {
                var readModel = new TECHNO_COMM_ReadModelInterface(UserContext);
                response.Body = readModel.GetCommercialContractServicesFromExpiredContract(contractId);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_EXPIREDCONTRACTDETAILS_EXCEPTION, ex));
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        public ApiResponse<List<ReadModel.CommercialContractExpiredResourceService>> GetServicesFromExpiredResource(int contractId)
        {
            var response = new ApiResponse<List<ReadModel.CommercialContractExpiredResourceService>>();

            try
            {
                var readModel = new TECHNO_COMM_ReadModelInterface(UserContext);
                response.Body = readModel.GetCommercialContractServicesFromExpiredResource(contractId);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_EXPIREDRESOURCESDETAILS_EXCEPTION, ex));
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        public ApiResponse<bool> PostMarkServiceExternal([FromBody]DTO.MarkServiceExternalRequest markServiceExternalRequest)
        {
            return ExecuteWorkflow<DTO.MarkServiceExternalRequest, bool>(markServiceExternalRequest);
        }

        public ApiResponse<bool> PostCancelService([FromBody]DTO.CancelServiceRequest cancelServiceRequest)
        {
            return ExecuteWorkflow<DTO.CancelServiceRequest, bool>(cancelServiceRequest);
        }

        public ApiResponse<bool> PostMarkItemExternal([FromBody]DTO.MarkItemExternalRequest markItemExternalRequest)
        {
            return ExecuteWorkflow<DTO.MarkItemExternalRequest, bool>(markItemExternalRequest);
        }

        public ApiResponse<bool> PostCancelItem([FromBody]DTO.CancelItemRequest cancelItemRequest)
        {
            return ExecuteWorkflow<DTO.CancelItemRequest, bool>(cancelItemRequest);
        }

        public ApiResponse<ReadModel.CommercialContractCustomerDetails> GetCustomerDetails(int loginId)
        {
            var response = new ApiResponse<ReadModel.CommercialContractCustomerDetails>();

            try
            {
                response.Body = DetailHelper.Create(UserContext).GetCustomerDetails(loginId);
                response.Success = true;
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CUSTOMERDETAILSINFO_EXCEPTION);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.CommercialContractNullWorkflowResult> PostContractMigration([FromBody]DTO.InsertCommercialContractMigrationRequest request)
        {
            return ExecuteWorkflow<DTO.InsertCommercialContractMigrationRequest, ReadModel.CommercialContractNullWorkflowResult>(request, new PostContractMigrationValidator(this));
        }

        public ApiResponse<ReadModel.CommercialContractNullWorkflowResult> PostCancelContractMigration([FromBody]DTO.CancelCommercialContractMigrationRequest request)
        {
            return ExecuteWorkflow<DTO.CancelCommercialContractMigrationRequest, ReadModel.CommercialContractNullWorkflowResult>(request, new PostCancelContractMigrationValidator(this));
        }

        public ApiResponse<ReadModel.CommercialContractMigrationConditions> GetContractMigrationConditions(int contractId)
        {
            var response = new ApiResponse<ReadModel.CommercialContractMigrationConditions>();

            try
            {
                var readModel = new TECHNO_COMM_ReadModelInterface(UserContext);
                response.Body = readModel.GetCommercialContractMigrationConditions(contractId);
                response.Success = true;
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CONTRACTMIGRATIONINFO_EXCEPTION);
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }

        public ApiResponse<ReadModel.UpdateCommercialContractInvoicingNoteResult> PutContractInvoicingNote([FromBody]DTO.UpdateCommercialContractInvoicingNoteRequest contractData)
        {
            return ExecuteWorkflow<DTO.UpdateCommercialContractInvoicingNoteRequest, ReadModel.UpdateCommercialContractInvoicingNoteResult>(contractData, new PutContractInvoicingNoteValidator(this));
        }

        public ApiResponse<List<ReadModel.CommercialContractListContractsActiveResources>> GetContracsCodeActiveResourcesByLogin(int loginId, string contractCode) {

            var response = new ApiResponse<List<ReadModel.CommercialContractListContractsActiveResources>>();

            try
            {
                var readModel = new TECHNO_COMM_ReadModelInterface(UserContext);
                response.Body = readModel.GetContracsCodeActiveResourcesByLogin(loginId, contractCode);
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_CONTRACTS_GET_ARTICLES_FAILED, e));
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        //public ApiResponse<ReadModel.CommercialContractDocument> GetContractDocument(string index)
        //{
        //    var response = new ApiResponse<ReadModel.CommercialContractDocument>();

        //    try
        //    {
        //        var helper =  CommercialContractsDocumentHelper.Create(UserContext);
        //        response.Body = helper.GetDocument(index);
        //        response.Success = true;
        //    }
     
        //    catch (Exception ex)
        //    {
        //        response.SetMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_DOCUMENTDOWNLOAD_EXCEPTION);
        //        response.ExceptionMessage = ex.ToString();
        //    }

        //    return response;
        //}

        //public ApiResponse<List<ReadModel.CommercialContractWelcomePacks>> GetCommercialContractWelcomePacks(int contractId)
        //{
        //    var response = new ApiResponse<List<ReadModel.CommercialContractWelcomePacks>>();

        //    try
        //    {
        //        var helper = CommercialContractsDocumentHelper.Create(UserContext);
        //        response.Body = helper.GetWelcomePacks(contractId);
        //        response.Success = true;
        //    }

        //    catch (Exception ex)
        //    {
        //        response.SetMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_DOCUMENTDOWNLOAD_EXCEPTION);
        //        response.ExceptionMessage = ex.ToString();
        //    }

        //    return response;
        //}





        #region SysIntConnector
        [HttpPost]
        public ApiResponse<ReadModel.CommercialContractFromSAP> PostCommercialContractFromSAP([FromBody] DTO.CommercialContractFromSAP contractRequest)
        {
            var response = new ApiResponse<ReadModel.CommercialContractFromSAP>();
            DTO.CommercialContractFromSAP_Request contract = new DTO.CommercialContractFromSAP_Request();
            string xCorrelationId = string.Empty;
            if (contractRequest != null && !String.IsNullOrWhiteSpace(contractRequest.xCorrelationId))
            {
                xCorrelationId = contractRequest.xCorrelationId;
            }
           
            List<ReadModel.CommercialContractSAPValidationResult> validationResult = new List<ReadModel.CommercialContractSAPValidationResult>();
            try
            {
                var validator = new CommercialContractSAPValidator(UserContext);
              
                if (contractRequest != null)
                {
                    contract = SAPDataMappingHelper.GetParsedDataFromSap(contractRequest);
                    xCorrelationId = contract.xCorrelationId;
                }
                validationResult = validator.Validate(contract);
                
               
                if (validationResult.Count > 0)
                {
                    response.Success = false;
                    response.ResultCode = MessageCodesSystem.VLD_SYS_WEBAPI_VALIDATION_FAILED.Code;
                    response.ResultMessage = MessageCodesSystem.VLD_SYS_WEBAPI_VALIDATION_FAILED.Message;
                    response.Body = new ReadModel.CommercialContractFromSAP {xCorrelationId= xCorrelationId, idRichiesta=null, validationResult = validationResult };
                }
                else
                {
                  //  var JsonContract = JsonConvert.SerializeObject(contract);
                    
                    return ExecuteWorkflow<DTO.CommercialContractFromSAP_Request, ReadModel.CommercialContractFromSAP>(contract);
                }
                
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();

                validationResult = new List<ReadModel.CommercialContractSAPValidationResult> { new ReadModel.CommercialContractSAPValidationResult
                {
                    errorCode = response.ResultCode,
                    errorMessage = response.ResultMessage
                }};
                response.Body = new ReadModel.CommercialContractFromSAP { xCorrelationId=xCorrelationId, idRichiesta = null, validationResult = validationResult };
            }
            catch (Exception ex)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesSystem.VLD_SYS_WEBAPI_VALIDATION_FAILED, ex));
                response.ExceptionMessage = ex.ToString();
            }

            return response;
        }
        [HttpPut]
        public ApiResponse<bool> PutCommercialContractFromSAPSetRetryExecution([FromBody]DTO.CommercialContractFromSAPSetRetryExecutionRequest richiesta)
        {
            return ExecuteWorkflow<DTO.CommercialContractFromSAPSetRetryExecutionRequest, bool>(richiesta);
        }



        [HttpPost]
        public ApiResponse<bool> DeleteSAPRequest([FromBody] DTO.CommercialContractFromSAPDeleteRequest request)
        {
            // return ExecuteWorkflow<DTO.CommercialContractFromSAPDeleteRequest, ReadModel.CommercialContractNullWorkflowResult>(new DTO.CommercialContractFromSAPDeleteRequest() { IDRichiesta = requestId}, new DeleteSAPRequestValidator(this));
            return ExecuteWorkflow<DTO.CommercialContractFromSAPDeleteRequest, bool>(request);
        }


        [HttpPut]
        public ApiResponse<ReadModel.CommercialContractSAPPreparaExportResponse> PutCommContractSAPPreparaExport([FromBody]DTO.CommercialContractSAPPreparaExportRequest data)
        {

            var response = new ApiResponse<ReadModel.CommercialContractSAPPreparaExportResponse>();
            var validationResult = new ReadModel.CommercialContractSAPPreparaExportResponse();
            bool IsValid = true;
            try
            {
                if (data.IsToValidate.GetValueOrDefault(false))
                {
                    var validator = new CommercialContractSAPPreparaExportValidator(UserContext);
                    if (data.IsCloudServices.GetValueOrDefault(false))
                        validationResult = validator.ValidateExportCloud(data);
                    else
                        validationResult = validator.ValidatePreparaExport(data);
                    IsValid = validationResult.IsValid;
                    
                }
                if (IsValid)
                {

                    return ExecuteWorkflow<DTO.CommercialContractSAPPreparaExportRequest, ReadModel.CommercialContractSAPPreparaExportResponse>(data);
 
                    /*var workflowResponse = ExecuteWorkflow<DTO.CommercialContractEvasion, bool>(contract);
                    response = new ApiResponse<ReadModel.CommercialContractEvasionResult>(workflowResponse);
                    response.Body = new ReadModel.CommercialContractEvasionResult { IsSuccess = workflowResponse.Success };*/
                
                }
                else
                {
                    response.Body = validationResult;
                    response.Success = true;
                    response.ResultCode = MessageCodesSystem.VLD_SYS_WEBAPI_VALIDATION_FAILED.Code;
                    response.ResultMessage = MessageCodesSystem.VLD_SYS_WEBAPI_VALIDATION_FAILED.Message;
                }
            }
            catch (WorkflowOperationException wex)
            {
                response.SetMessageCode(wex.MessageCode);
                response.ExceptionMessage = wex.SystemException.ToStringEx();
            }
            catch (Exception ex)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_COMMCONTRACTSAP_PREPARAEXPORT_EXCEPTION, ex));
                response.ExceptionMessage = ex.ToString();
            }

            return response;
           
        }

        [HttpPut]
        public ApiResponse<bool> PutCommContractSAPResetPrepara([FromBody] DTO.CommercialContractSAPResetPreparaRequest richiesta)
        {
            return ExecuteWorkflow<DTO.CommercialContractSAPResetPreparaRequest, bool>(richiesta);
        }
        [HttpGet]
        public ApiResponse<List<ReadModel.CommContractSAPRichiesteData>> GetCommContractSAPRichieste(int? idRichiesta, int? idOperazione, int? idContratto, int? idVersione, string codiceContratto, int? codiceOperazione, string operazione, int? idLogin, int? idAnagrafica, string idStatiRichiesta, string sortBy, string sortMode, int? limit)
        {
            var response = new ApiResponse<List<ReadModel.CommContractSAPRichiesteData>>();

            var technoReadModel = new TECHNO_COMM_ReadModelInterface(UserContext);
            
            try
            {

                response.Body = technoReadModel.GetCommercialContractSAPRichieste(idRichiesta, idOperazione, idContratto, idVersione, codiceContratto, codiceOperazione, operazione, idLogin, idAnagrafica, idStatiRichiesta, sortBy, sortMode, limit);
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_GET_COMMCONTRACTSAP_RICHIESTE, e));
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        [HttpGet]
        public ApiResponse<ReadModel.CommContractSAPRichiestaDataDetail> GetCommContractSAPRichiestaDetail(int idRichiesta)
        {
            var response = new ApiResponse<ReadModel.CommContractSAPRichiestaDataDetail>();

            var technoReadModel = new TECHNO_COMM_ReadModelInterface(UserContext);

            try
            {

                response.Body = technoReadModel.GetCommercialContractSAPRichiestaDetail(idRichiesta);
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_GET_COMMCONTRACTSAP_RICHIESTE, e));
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }

        [HttpGet]
        public ApiResponse<List<ReadModel.CommercialContractSAPOperazioni>> GetCommContractSAPOperazioni(int? idOperazione, int? codiceOperazione , string operazione )
        {
            var response = new ApiResponse<List<ReadModel.CommercialContractSAPOperazioni>>();

            var technoReadModel = new TECHNO_COMM_ReadModelInterface(UserContext);

            try
            {

                response.Body = technoReadModel.GetCommercialContractSAPOperazioni(idOperazione, codiceOperazione, operazione);
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_GET_COMMCONTRACTSAP_OPERAZIONI, e));
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }
        
        [HttpGet]
        public ApiResponse<List<ReadModel.CommercialContractSAPStatiRichieste>> GetCommContractSAPStatiRichieste(int? idStatoRichiesta, bool? isOpen, bool? isClosed, bool? isFailed )
        {    
            var response = new ApiResponse<List<ReadModel.CommercialContractSAPStatiRichieste>>();
            var technoReadModel = new TECHNO_COMM_ReadModelInterface(UserContext);
            try
            {

                response.Body = technoReadModel.GetCommercialContractSAPStatiRichieste(idStatoRichiesta, isOpen, isClosed,isFailed);
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_GET_COMMCONTRACTSAP_STATIRICHIESTE, e));
                response.ExceptionMessage = e.ToString();
            }
            return response;
        }

        [HttpGet]
        public ApiResponse<ReadModel.CommercialContractSAPSequenzaEsecuzione> GetCommContractSAPSequenzaEsecuzione(int? idRichiesta, int? idSequenza)
        {
            var response = new ApiResponse<ReadModel.CommercialContractSAPSequenzaEsecuzione>();
            var technoReadModel = new TECHNO_COMM_ReadModelInterface(UserContext);
            try
            {
                response.Body = technoReadModel.GetCommercialContractSAPSequenzaEsecuzione(idRichiesta,idSequenza);
                response.Success = true;

            }
            catch(Exception e)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_GET_COMMCONTRACTSAP_SEQUENZAESECUZIONE, e));
                response.ExceptionMessage = e.ToString();
            }
            return response;
        }
        [HttpGet]
        public ApiResponse<List<ReadModel.CommercialContractSAPSequenzaEsecuzione>>GetCommContractSAPSequenzaEsecuzioneOperazioni(int? idRichiesta, int? idSequenza)
        {
            
            var response = new ApiResponse<List<ReadModel.CommercialContractSAPSequenzaEsecuzione>>();
            var technoReadModel = new TECHNO_COMM_ReadModelInterface(UserContext);
            try
            {
                response.Body = technoReadModel.GetCommercialContractSAPSequenzaEsecuzioneOperazioni(idRichiesta, idSequenza);
                response.Success = true;

            }
            catch (Exception e)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_GET_COMMCONTRACTSAP_SEQUENZAESECUZIONE, e));
                response.ExceptionMessage = e.ToString();
            }
            return response;
        }

        [HttpGet]
        public ApiResponse<ReadModel.CommercialContractSAPSearchLookup> GetSearchSAPLookup()
        {
            var response = new ApiResponse<ReadModel.CommercialContractSAPSearchLookup>();

            try
            {
                var readModel = new TECHNO_COMM_ReadModelInterface(UserContext);
                response.Body = new ReadModel.CommercialContractSAPSearchLookup
                {
                    ContractSAPOperazioni = readModel.GetCommercialContractSAPOperazioni(),
                    ContractSAPStatiRichieste = readModel.GetCommercialContractSAPStatiRichieste()
                };
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_CONTRACTS_GET_SEARCH_LOOKUP, e));
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }
        [HttpGet]
        public ApiResponse<ReadModel.CommercialContractSAPRequestsInfoResult> GetCommContractSAPRichiestePaginate(string ragioneSociale = null, string login = null, int? iDOperazione = null, string codiceContratto = null,
            string iDStatiRichiesta = null, string sortBy = null, string sortMode = null, int ? currentPage = null, int? pageSize = null)
        {
            var response = new ApiResponse<ReadModel.CommercialContractSAPRequestsInfoResult>();

            try
            {
                var readModel = new TECHNO_COMM_ReadModelInterface(UserContext);
                response.Body = readModel.GetCommContractSAPRichiestePaginate(ragioneSociale, login, iDOperazione, codiceContratto, iDStatiRichiesta, sortBy, sortMode, currentPage, pageSize);
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_GET_COMMCONTRACTSAP_RICHIESTE, e));
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }
        [HttpGet]
        public ApiResponse<ReadModel.CommercialContractSAPExportContractsInfoResult> GetCommContractSAPExportContractsPaginato(string partitaIva = null, string ragioneSociale = null, string login = null,string contractCode = null, string contractCodeList = null, int? orderId = null, string multiOrderId = null, int? salesOperatorAddressId = null, bool? isCloudServices = null, string iDStatiPreparazione = null, string iDStatiExport = null, DateTime? exportDateFrom = null, DateTime? exportDateTo = null, string sortBy = null, string sortMode = null, int? currentPage = null, int? pageSize = null)
        {                                                          
            var response = new ApiResponse<ReadModel.CommercialContractSAPExportContractsInfoResult>();
            try
            {
                var readModel = new TECHNO_COMM_ReadModelInterface(UserContext);
                response.Body = readModel.GetCommContractSAPExportContractsPaginato(partitaIva, ragioneSociale, login, contractCode, contractCodeList, orderId, multiOrderId, salesOperatorAddressId, isCloudServices,iDStatiPreparazione, iDStatiExport, exportDateFrom, exportDateTo, sortBy, sortMode, currentPage, pageSize);
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_GET_COMMCONTRACTSAP_EXPORTCONTRACTS, e));
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }
        [HttpGet]
        public ApiResponse<List<ReadModel.CommContractsSAPExportContractsData>> GetCommContractSAPExportContracts(int? idExport=null,  int? idContratto=null, string codiceContratto=null,string contractsIDList=null, bool? isCloudServices = null, string idStatiPreparazione=null,string idStatiExport=null,string sortBy=null, string sortMode=null, int? limit=null )
        {
            var response = new ApiResponse<List<ReadModel.CommContractsSAPExportContractsData>>();

            var technoReadModel = new TECHNO_COMM_ReadModelInterface(UserContext);

            try
            {
                response.Body = technoReadModel.GetCommContractSAPExportContracts(idExport, idContratto, codiceContratto, contractsIDList, isCloudServices, idStatiPreparazione,idStatiExport, sortBy, sortMode, limit);
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_GET_COMMCONTRACTSAP_EXPORTCONTRACTS, e));
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }
        [HttpGet]
        public ApiResponse<List<ReadModel.CommContractsSAPContractsCloudComputingData>> GetCommContractsSAPContractsCloudComputing(string login = null, string cloudLogin = null, string contractCode = null, int? idCloudComputing = null, int? idLogin = null, int? commContractsID = null, int? flexibleContractID = null)
        {
            var response = new ApiResponse<List<ReadModel.CommContractsSAPContractsCloudComputingData>>();
            var technoReadModel = new TECHNO_COMM_ReadModelInterface(UserContext);

            try
            {
                response.Body = technoReadModel.GetCommContractsSAPContractsCloudComputing(login, cloudLogin, contractCode, idCloudComputing, idLogin, commContractsID, flexibleContractID);
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_GET_COMMCONTRACTSAP_CONTRACTSCLOUDCOMPUTING, e));
                response.ExceptionMessage = e.ToString();
            }

            return response;
        }
        [HttpGet]
        public ApiResponse<List<ReadModel.CommercialContractSAPExportContractsDetail>> GetCommContractSAPExportContractsDetail(int? idExport, int? idDetail, bool? isToPrepare, bool? isToExport)
        {
            var response = new ApiResponse<List<ReadModel.CommercialContractSAPExportContractsDetail>>();
            var technoReadModel = new TECHNO_COMM_ReadModelInterface(UserContext);
            try
            {
                response.Body = technoReadModel.GetCommContractsSAPExportContractsDetail(idExport, idDetail, isToPrepare, isToExport);
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_GET_COMMCONTRACTSAP_EXPORTCONTRACTS, e));
                response.ExceptionMessage = e.ToString();
            }
            return response;
        }

        [HttpGet]
        public ApiResponse<List<ReadModel.CommercialContractSAPExportContractsPrepareAction>> GetCommContractSAPExportContractsPrepareAction(int? idAction, int? idExport, int? idSequenza, bool? eseguita)
        {
            var response = new ApiResponse<List<ReadModel.CommercialContractSAPExportContractsPrepareAction>>();
            var technoReadModel = new TECHNO_COMM_ReadModelInterface(UserContext);
            try
            {
                response.Body = technoReadModel.GetCommercialContractSAPExportContractsPrepareAction(idAction, idExport, idSequenza, eseguita);
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_GET_COMMCONTRACTSAP_EXPORTCONTRACTS, e));
                response.ExceptionMessage = e.ToString();
            }
            return response;
        }
        [HttpGet]
        public static DTO.CommercialContractFromSAPDefaultValues GetCommercialContractSAPDefaultValues(Interfaces.Common.UserContext userContext)
        {
            var readModel = new TECHNO_COMM_ReadModelInterface(userContext);

            int billingTypeId = 7; //Fatturazione Unica
            ReadModel.CommercialContractBillingType billingType = readModel.GetCommercialContractBillingType(billingTypeId);

            DTO.CommercialContractFromSAPDefaultValues result = new DTO.CommercialContractFromSAPDefaultValues()
            {
                IdTerminiPagamento = 2, //Rimessa diretta
                IdTerminiPagamentoOneTime = 2, // Rimessa diretta
                IdTipoFatturazione = billingType.BillingTypeId, //Fatturazione Unica
                FrequenzaMensileFatturazione = billingType.MonthlyFrequency, //Fatturazione Unica
                //TipoServizio = (DTO.CommercialContractServiceType)DTO.Enums.CommContractsServiceType.DedicatedServer, //server dedicati
                /* altri parametri fissi */
                CompanyId=1,
                BrandId =2,
                SendMailToCustomer=false,
                IsBillingBody =true,
                IsBillingLocked=false,
                IsBillingPostponed=false,
                IsBillingManually = false,
                Notes = new List<DTO.CommercialContractNote>(),
                Attachments = new List<DTO.CommercialContractAttachmentInfo>()
            };

            return result;
        }

        [HttpGet]
        public ApiResponse<List<ReadModel.CommercialContractSAPInvioEsitoLog>> GetCommContractSAPInvioEsitoLog(int? idRichiesta)
        {

            var response = new ApiResponse<List<ReadModel.CommercialContractSAPInvioEsitoLog>>();
            var technoReadModel = new TECHNO_COMM_ReadModelInterface(UserContext);
            try
            {
                response.Body = technoReadModel.GetCommercialContractSAPInvioEsitoLog(idRichiesta);
                response.Success = true;

            }
            catch (Exception e)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_GET_COMMCONTRACTSAP_INVIOESITOLOG, e));
                response.ExceptionMessage = e.ToString();
            }
            return response;
        }
        [HttpPost]
        public ApiResponse<ReadModel.CommercialContractSAPCallback_Response.DedicatedServerContract_Response> OldSendCallbackToSAP(DTO.CommercialContractFromSAP_Response parData)
        {
            var responseCallBack = new ApiResponse<ReadModel.CommercialContractSAPCallback_Response.DedicatedServerContract_Response>();
            var readModel = new TECHNO_COMM_ReadModelInterface(null);
            ReadModel.CommercialContractSAPCallback_Response.DedicatedServerContract_Response callBackResponse = null;
            string SAPApiUrlBase = ConfigurationManager.AppSettings["SAP.ApiBaseUrl"];
            string sendDedicatedServerContractUrl =  SAPHelpers.CustomPath.Join(SAPApiUrlBase, "dedicatedservercontract", "result");
            Aruba.ServiceReferences.ServiceManager service = new ServiceReferences.ServiceManager(); 

            string myProtocol = string.Empty;
            string defaultProtocol = string.Empty;
            try
            {
                var result = readModel.RequestClientCredentialsTokenAsync();// CallbackSAPKeyCloak();
                if (!String.IsNullOrWhiteSpace(result.access_token))
                {
                    /* inserire la chiamata qui */
                    using (var httpClient = new System.Net.Http.HttpClient())
                    {
                          
                        using (var request = new System.Net.Http.HttpRequestMessage(new System.Net.Http.HttpMethod("POST"), sendDedicatedServerContractUrl))
                        {
                            System.Net.ServicePoint mySP = System.Net.ServicePointManager.FindServicePoint(new Uri(sendDedicatedServerContractUrl));
                            myProtocol = mySP.ProtocolVersion.ToString();
                            defaultProtocol = System.Net.ServicePointManager.SecurityProtocol.ToString();
                            var json = Newtonsoft.Json.JsonConvert.SerializeObject(parData);
                            request.Content = new System.Net.Http.StringContent(json, System.Text.Encoding.UTF8, "application/json");
                            
                            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", result.access_token);
                            
                            var response = httpClient.PostAsync(sendDedicatedServerContractUrl, request.Content).Result;
                            /* aggiungere il modello di ritorno corretto  e impostarlo correttamente in responseCallBack */
                            if (response.StatusCode == System.Net.HttpStatusCode.OK)
                            {
                                responseCallBack.Success = true;
                            }
                            else
                            {
                               
                                string responseResult = response.Content.ReadAsStringAsync().Result;
                                if(response.StatusCode==System.Net.HttpStatusCode.BadRequest)
                                    callBackResponse = Interfaces.Helpers.CCSAPHelpers.DeserializeResultFromSap(responseResult);
                                

                                if (callBackResponse != null)
                                {
                                    responseCallBack.Body = callBackResponse;
                                    responseCallBack.ResultMessage = String.Format("[Error]: {0}, [Detail]: {1}", MessageCodesCommercialContracts.ERR_COMMCONTRACTS_GET_COMMCONTRACTSAP_INVIOESITOLOG.Message, JsonSerializer.ObjectToString(callBackResponse));
                                  
                                }
                                else
                                {
                                    responseCallBack.ResultMessage = String.Format("{0}: {1} - {2}", MessageCodesCommercialContracts.ERR_COMMCONTRACTS_GET_COMMCONTRACTSAP_INVIOESITOLOG.Message, response.StatusCode.ToString(), responseResult);
                                }
                                
                                responseCallBack.Success = false;
                                responseCallBack.ResultCode = MessageCodesCommercialContracts.ERR_COMMCONTRACTS_GET_COMMCONTRACTSAP_INVIOESITOLOG.ToString();

                            }
                        }
                    }

                    /*
                   * https://sysint-commercialcontract-fork.devops.aruba.it/api/v1/dedicatedservercontract/result
                    * 
                    * Tutto ok: status code 200 senza body
                    * Errore di validazione: status code 400 con quel body di esempio
                    * Errore non gestito: status code 500
                    */
                }
                else
                {
                    responseCallBack.Success = false;
                    responseCallBack.ResultCode = MessageCodesCommercialContracts.ERR_COMMCONTRACTS_GET_COMMCONTRACTSAP_INVIOESITOLOG.ToString();
                    responseCallBack.ResultMessage = String.Format("{0}: {1} - {2}", MessageCodesCommercialContracts.ERR_COMMCONTRACTS_GET_COMMCONTRACTSAP_INVIOESITOLOG.Message, result.error, result.error_description);
                }

            }
            catch (Exception ex)
            {
                //throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_GET_COMMCONTRACTSAP_INVIOESITOLOG.AddPar(ex.ToString()));
                responseCallBack.Success = false;
                responseCallBack.ResultCode = MessageCodesCommercialContracts.ERR_COMMCONTRACTS_GET_COMMCONTRACTSAP_INVIOESITOLOG.ToString();
                responseCallBack.ResultMessage = String.Format("{0}: {1} - {2} - ProtocolVersion({3})-default({4})", MessageCodesCommercialContracts.ERR_COMMCONTRACTS_GET_COMMCONTRACTSAP_INVIOESITOLOG.Message, ex.InnerException, ex.StackTrace, myProtocol, defaultProtocol);
            }
            
            return responseCallBack;
            
        }
        [HttpPost]
        public ApiResponse<ReadModel.CommercialContractSAPCallback_Response.DedicatedServerContract_Response> SendCallbackToSAP(DTO.CommercialContractFromSAP_Response parData)
        {
            var responseCallBack = new ApiResponse<ReadModel.CommercialContractSAPCallback_Response.DedicatedServerContract_Response>();
            try
            {
                string SAPApiUrlBase = ConfigurationManager.AppSettings["SAP.ApiBaseUrl"];
              
                var readModel = new TECHNO_COMM_ReadModelInterface(null);

                var result = readModel.RequestClientCredentialsTokenAsync();

                if (!String.IsNullOrWhiteSpace(result.access_token))
                {
                    
                    var sysIntConnectorInterfaces = new  SysIntConnectorInterfaces(SAPApiUrlBase, result.access_token);

                    ReadModel.CommercialContractSAPCallback_Response resultSendCallback = sysIntConnectorInterfaces.SendCallbackToSAP(parData);
                    responseCallBack = new ApiResponse<ReadModel.CommercialContractSAPCallback_Response.DedicatedServerContract_Response>
                    {
                        Success = resultSendCallback.Success,
                        ResultCode = resultSendCallback.Success ? String.Empty : resultSendCallback.ResultCode,
                        ResultMessage = resultSendCallback.Success ? String.Empty : resultSendCallback.ResultMessage,
                        Body = (!resultSendCallback.Success && resultSendCallback.DedicatedServerResponse != null) ? resultSendCallback.DedicatedServerResponse : null
                    };
                }
                else
                {
                    responseCallBack.Success = false;
                    responseCallBack.ResultCode = MessageCodesCommercialContracts.ERR_COMMCONTRACTS_GET_COMMCONTRACTSAP_INVIOESITOLOG.ToString();
                    responseCallBack.ResultMessage = String.Format("{0}: {1} - {2}", MessageCodesCommercialContracts.ERR_COMMCONTRACTS_GET_COMMCONTRACTSAP_INVIOESITOLOG.Message, result.error, result.error_description);
                }

            }
            catch (Exception ex)
            {
                responseCallBack.Success = false;
                responseCallBack.ResultCode = MessageCodesCommercialContracts.ERR_COMMCONTRACTS_GET_COMMCONTRACTSAP_INVIOESITOLOG.ToString();
                responseCallBack.ResultMessage = String.Format("{0}: {1})", MessageCodesCommercialContracts.ERR_COMMCONTRACTS_GET_COMMCONTRACTSAP_INVIOESITOLOG.Message, ex.InnerException, ex.StackTrace);
            }

            return responseCallBack;
        }
        [HttpPost]
        public ApiResponse<bool> PostDeleteCommContractsSAPSubentriPosizioniSAP([FromBody] DTO.CommercialContractDeleteSubentriPosizioniSAP deleteSubentriPosizioniSAP)
        {
            return ExecuteWorkflow<DTO.CommercialContractDeleteSubentriPosizioniSAP, bool>(deleteSubentriPosizioniSAP);
        }

        [HttpGet]
        public ApiResponse<List<ReadModel.CommContractsSAPMaterialMappings>>GetSAPMaterialMappings(int articoloPacchetto,string listIdArticoliPacchetto=null,string listIdArticoliExtra=null,string listIdArticoliSconto=null,bool isDiscountService=false) {
            var response = new ApiResponse<List<ReadModel.CommContractsSAPMaterialMappings>>();
            var technoReadModel = new TECHNO_COMM_ReadModelInterface(UserContext);

            List<int> IdArticoliPacchetto = new List<int>();
            List<int> IdArticoliExtra = new List<int>();
            List<int> IdArticoliSconto = new List<int>();
            

            try
            {
                if (!String.IsNullOrWhiteSpace(listIdArticoliPacchetto))
                    IdArticoliPacchetto = Array.ConvertAll(listIdArticoliPacchetto.Split(','), int.Parse).ToList();
                    //IdArticoliPacchetto = listIdArticoliPacchetto.Split(',').ToListInt();
                    /*.Where(m => int.TryParse(m, out _))
                    .Select(m => int.Parse(m))
                    .ToList();*/
                if (!String.IsNullOrWhiteSpace(listIdArticoliExtra))
                    IdArticoliExtra = Array.ConvertAll(listIdArticoliExtra.Split(','), int.Parse).ToList();
                //IdArticoliExtra = listIdArticoliExtra.Split(',').ToListInt();
                /*.Where(m => int.TryParse(m, out _))
                .Select(m => int.Parse(m))
                .ToList();*/
                if (!String.IsNullOrWhiteSpace(listIdArticoliSconto))
                    IdArticoliSconto = Array.ConvertAll(listIdArticoliSconto.Split(','), int.Parse).ToList();

                var dbContext = new CommercialContractSysIntSapS4Migration.MappingMySqlDalBase();
                var result = dbContext.GetSAPMaterialMappings(articoloPacchetto, IdArticoliPacchetto, IdArticoliExtra,IdArticoliSconto,isDiscountService);

                response.Body = result;
                response.Success = true;
            }
            catch (Exception e)
            {
                response.SetMessageCode(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_GET_COMMCONTRACTSAP_EXPORTCONTRACTS, e));
                response.ExceptionMessage = e.ToString();
            }

            return response;

           
        }
        #endregion
    }
}