using System;
using System.Collections.Generic;
using System.Linq;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.Business.Notifications.Model.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Operator.CommercialContract;
using NTF = Aruba.WebApi.Client.Notifications;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using CloudComputing = Aruba.ServiceReferences.CloudComputing;
using Aruba.ServiceReferences;
using Aruba.Technorail.DAL;

namespace Aruba.Workflow.Operator
{
    public class OPFixGatewayEdgeCommercialContract : OperationBase<DTO.WFFixGatewayEdgeCommercialContract_Request, ReadModel.WFFixGatewayEdgeCommercialContract_Response, NullWorkflowOperationValidator<DTO.WFFixGatewayEdgeCommercialContract_Request>>
    {
        public override bool CanReverse
        {
            get { return true; }
        }
        public override bool CanRetry
        {
            get { return true; }
        }
        private TECHNO_COMM_ReadModelInterface technoCommReadModelInterface;
        private TECHNO_COMM_ModelInterface technoCommModelInterface;
        private ArubaTechnorailDAL technorailDal = new ArubaTechnorailDAL();

        public OPFixGatewayEdgeCommercialContract(DTO.WFFixGatewayEdgeCommercialContract_Request parameter) : base(parameter) { }
        public override void Run()
        {

            Result = new ReadModel.WFFixGatewayEdgeCommercialContract_Response();

            technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);

            MessageCode processingResult = null;

            try
            {
                
                List<ReadModel.CommercialContractPrivateCloud> contractsPrivateCloud = technoCommReadModelInterface.GetCommercialContractsPrivateCloud();

                foreach (ReadModel.CommercialContractPrivateCloud contractPrivateCloud in contractsPrivateCloud)
                {
                    int loginId = contractPrivateCloud.LoginID;
                    int contractId = contractPrivateCloud.CommContractsID;
                    string contractCode = contractPrivateCloud.ContractCode;
                     
                    //todo: da togliere   
                    //loginId = 10294797;
                    //contractId = 1023;

                    processingResult = ProcessContract(loginId, contractId, contractCode);

                }

            }
            catch (Exception ex)
            {
                processingResult = ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_FIXGATEWAYEDGE_EXCEPTION, ex);
            }

            if (processingResult != null)
            {
                throw new WorkflowOperationException(processingResult);
            }
        }

        private MessageCode ProcessContract(int loginId, int contractId, string contractCode)
        {
            var processingResult = new ReadModel.WFFixGatewayEdgeCommercialContract_Response_DataProcessed
            {
                ContractCode = contractCode,                
                Success = true,
                Error = string.Empty
            };

            try
            {
                ReadModel.CommercialContract contract = new ReadModel.CommercialContract();
                ReadModel.CommercialContractBasicInfo contractInfo = new ReadModel.CommercialContractBasicInfo();              

                contract = technoCommReadModelInterface.GetCommercialContract(contractId);
                contractInfo = technoCommReadModelInterface.GetCommercialContractBasicInfo(contractId);

                bool forceNewVersion = false;

                var serviceManager = new ServiceManager();
                CloudComputing.CloudComputingSoapClient cloudComputingService = serviceManager.GetCloudComputingService();

                List<int> listIdArticles = new List<int>();
                listIdArticles.Add(3215); //Gateway EDGE Avanzato

                if (contract.IsFullyEvaded && !contract.IsDraft)
                {

                    List<ReadModel.CommercialContractService> servicesForUpdate = contract.ContractServices.Where(x => x.ServiceArticleId == 3183 && x.Items.Any(y => y.ArticleId == 3214)).ToList();

                    if (servicesForUpdate.Count() > 0)
                    {

                        List<DTO.CommercialContractService> contractServices = new List<DTO.CommercialContractService>();
                        if (contractServices != null)
                        {
                            foreach (var serviceContract in contract.ContractServices)
                            {
                                contractServices.Add(ServiceToUpdateEntity(serviceContract));
                            }
                        }

                        forceNewVersion = true;

                        MessageBrokerResponse result = UpdateContract(contract, contractInfo, contractServices, forceNewVersion);

                        if (!result.Success)
                        {
                            processingResult.Success = false;
                            processingResult.Error = "Update Errore:" + result.ResultMessage;
                        }
                        else
                        {

                            CloudComputing.WebServiceResultOfListOfCloudComputingResource resources = cloudComputingService.GetResourcesByArticleId(loginId, listIdArticles.ToArray());
                            if (resources.Success && resources.Value != null)
                            {
                                List<string> returnedResourceCodesList = resources.Value.SelectMany(product => product.Resources.Select(resource => resource.ResourceCode)).ToList();

                                if (returnedResourceCodesList.Count > 0)
                                {
                                    List<ReadModel.CommercialContractService> services = contract.ContractServices.Where(x => x.ServiceArticleId == 3183).ToList();

                                    foreach (ReadModel.CommercialContractService service in services)
                                    {
                                        List<ReadModel.CommercialContractServiceItem> items = service.Items.Where(x => x.ArticleId == 3214).ToList();

                                        if (items.Count() == 1)
                                        {

                                            //leggo i dati per fare l'evasione
                                            ReadModel.CommercialContractEvasionDetails contractEvasion = new ReadModel.CommercialContractEvasionDetails();
                                            contractEvasion = Aruba.WebApi.Operator.Controllers.CommercialContract.DetailHelper.Create(UserContext).GetEvasion(contractId, null);

                                            //cambiando la revisione, con l'update cambia anche il serviceID
                                            ReadModel.CommercialContractEvasionService contractServiceNew = contractEvasion.ContractServices.Where(x => x.PreviousServiceId == service.ServiceId).SingleOrDefault();

                                            if (contractServiceNew != null)
                                            {
                                                //cerco resource code disponbile dalla chiamata cloud
                                                char[] charsToTrim = { ' ' };
                                                ReadModel.CommercialContractServiceMetadata dCMetaData = service.ServiceMetadataCollection.Where(x => x.Key == "Datacenter").SingleOrDefault();
                                                if (dCMetaData != null)
                                                {
                                                    string dataCenter = dCMetaData.Value.Trim(charsToTrim);
                                                    string resourceCode = SearchResourceCodeAviable(dataCenter, returnedResourceCodesList, contract.ContractId, contract.ContractVersionId);
                                                    if (!string.IsNullOrEmpty(resourceCode))
                                                    {
                                                        //aggiorno risorsa per del service
                                                        MessageBrokerResponse resultAssignedResource = UpdateAssignedResources(contractEvasion, contractServiceNew.ServiceId, resourceCode);

                                                        if (!resultAssignedResource.Success)
                                                        {
                                                            processingResult.Success = false;
                                                            processingResult.Error = "Errore assegnazione risorsa " + resourceCode + " ServiceId " + contractServiceNew.ServiceId + " Err:" + resultAssignedResource.ResultMessage;
                                                        }
                                                        else
                                                        {
                                                            MessageBrokerResponse resultEvasion = UpdateContractEvasion(contractEvasion, contractServiceNew.ServiceId);
                                                            if (!resultEvasion.Success)
                                                            {
                                                                processingResult.Success = false;
                                                                processingResult.Error = "Errore evasione " + resultEvasion.ResultMessage;
                                                            }
                                                            else
                                                            {
                                                                //cancello edge standard

                                                                ReadModel.CommercialContractServiceItem item = service.Items.Where(x => x.ArticleId == 3214).SingleOrDefault();
                                                                if (item != null)
                                                                {

                                                                    DTO.CancelItemRequest cancelItem = new DTO.CancelItemRequest();
                                                                    List<int> itemIds = new List<int>();
                                                                    itemIds.Add(item.ServiceItemId);
                                                                    cancelItem.ItemIds = itemIds;
                                                                    cancelItem.ServiceArticleId = service.ServiceArticleId;
                                                                    cancelItem.ServiceId = service.ServiceId;

                                                                    MessageBrokerResponse resultCancelItem = ExecuteWorkflow("Aruba.Workflow.Operator", "Aruba.Workflow.Operator.WFCancelItem", cancelItem, false);
                                                                    if (!resultCancelItem.Success)
                                                                    {
                                                                        processingResult.Success = false;
                                                                        processingResult.Error = "Errore richiesta cancellazione itemid " + service.Items[0].ServiceItemId;
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                    else
                                                    {
                                                        processingResult.Success = false;
                                                        processingResult.Error = "Errore, risorsa non disponbile per DataCenter " + dataCenter;
                                                    }
                                                }
                                                else
                                                {
                                                    processingResult.Success = false;
                                                    processingResult.Error = "Errore, Datacenter non trovato nei metadati per ServiceId" + service.ServiceId;
                                                }
                                            }
                                            else
                                            {
                                                processingResult.Success = false;
                                                processingResult.Error = "Errore, ServiceId " + service.ServiceId + " non trovato in PreviousServiceId dopo update ";
                                            }
                                        }
                                        else
                                        {
                                            //in produzione non sono presenti due edge standard, in questo else non dovrebbe mai andarci
                                        }
                                    }
                                }
                                else
                                {
                                    processingResult.Success = false;
                                    processingResult.Error = "Errore, non è stato trovato dalla chiamata GetResourcesByArticleId per la login:" + contract.LoginId + " resourceCode per edge avanzati";

                                }
                            }
                            else
                            {
                                processingResult.Success = false;
                                processingResult.Error = "Errore chiamata GetResourcesByArticleId per la login:" + contract.LoginId;
                            }
                        }
                    }
                }
                else if (!contract.IsDraft)
                {
                    List<ReadModel.CommercialContractService> servicesForUpdate = contract.ContractServices.Where(x => x.ServiceArticleId == 3183 && x.Items.Any(y => y.ArticleId == 3214)).ToList();

                    if (servicesForUpdate.Count() > 0)
                    {

                        List<DTO.CommercialContractService> contractServices = new List<DTO.CommercialContractService>();
                        if (contractServices != null)
                        {
                            foreach (var serviceContract in contract.ContractServices)
                            {
                                contractServices.Add(ServiceToUpdateEntity(serviceContract));
                            }
                        }

                        forceNewVersion = false;

                        MessageBrokerResponse result = UpdateContract(contract, contractInfo, contractServices, forceNewVersion);

                        if (!result.Success)
                        {
                            processingResult.Success = false;
                            processingResult.Error = "Update Errore:" + result.ResultMessage;
                        }
                        else
                        {
                            processingResult.Success = true;
                            processingResult.Error = "Update senza evasione";
                        }
                    }
                }
                else if (contract.IsDraft)
                {
                    processingResult.Success = false;
                    processingResult.Error = "Il contratto è in bozza";

                }
            }
            catch (Exception ex)
            {
                processingResult.Success = false;
                processingResult.Error = ex.Message;
            }

            Result.DataProcessed.Add(processingResult);

            if (Result.DataProcessed.Count() > 0 && Result.DataProcessed.Any(x => !x.Success))
            {
                //mettere errore gestito
                return MessageCodesCommercialContracts.ERR_COMMCONTRACTS_FIXGATEWAYEDGE_INCOMPLETE;
            }

            return null;
        }

        private string SearchResourceCodeAviable(string dataCenter, List<string> returnedResourceCodesList, int contractId, int? ContractVersionId) {
            
            char[] charsToTrim = {' '};

            foreach (string resourceCode in returnedResourceCodesList)
            {
                string[] splitResourceCode = resourceCode.Split('-');
                                
                if (dataCenter.Equals(splitResourceCode[0].Trim(charsToTrim)))
                {
                    List<string> resourceCodesAviable = new List<string>();
                    resourceCodesAviable.Add(resourceCode);

                    List<ReadModel.CommercialContractEvasionUsedResourceCode> resourceCodeUsed = technoCommReadModelInterface.GetCommercialContractEvasionUsedResourceCodes(resourceCodesAviable, contractId, ContractVersionId.Value);
                    if (resourceCodeUsed.Count() == 0)
                    {
                        return resourceCode;
                    }
                }
            }

            return "";
        }

        private MessageBrokerResponse UpdateAssignedResources(ReadModel.CommercialContractEvasionDetails contractEvasion, int contractServiceId, string resourceCode)
        {
            DTO.CommercialContractServiceAssignedResources updateAssignedResources = ContractToAssignedResourcesEntity(contractEvasion, contractServiceId, resourceCode);
            return ExecuteWorkflow("Aruba.Workflow.Operator", "Aruba.Workflow.Operator.WFAssignCommercialContractServiceResources", updateAssignedResources, false);
        }
        private MessageBrokerResponse UpdateContractEvasion(ReadModel.CommercialContractEvasionDetails contractEvasion, int contractServiceId)
        {
            DTO.CommercialContractEvasion updateContractEvasion = ContractToEvasionEntity(contractEvasion, contractServiceId);
            return ExecuteWorkflow("Aruba.Workflow.Operator", "Aruba.Workflow.Operator.WFContractEvasion", updateContractEvasion, false);
        }

        private DTO.CommercialContractServiceAssignedResources ContractToAssignedResourcesEntity(ReadModel.CommercialContractEvasionDetails contractEvasion, int contractServiceId, string resourceCode)
        {

            DTO.CommercialContractServiceAssignedResources serviceAssignedResources = new DTO.CommercialContractServiceAssignedResources
            {
                ContractId = contractEvasion.ContractId,
                ContractVersionId = contractEvasion.ContractVersionId,
                LoginId = contractEvasion.LoginId,
                ContractServiceId = contractServiceId
            };

            serviceAssignedResources.AssignedResources = new List<DTO.CommercialContractServiceItemAssignedResource>();
            if (contractEvasion.ContractServices != null)
            {               
                ReadModel.CommercialContractEvasionService contractService = contractEvasion.ContractServices.Where(x => x.ServiceId == contractServiceId).SingleOrDefault();
                if (contractService != null)
                {
                    ReadModel.CommercialContractEvasionServiceItem contractItem = contractService.Items.Where(x => x.ArticleId == 3215).OrderByDescending(x=>x.ServiceItemId).FirstOrDefault();
                    if (contractItem != null)
                    {
                        DTO.CommercialContractServiceItemAssignedResource itemAssignedResource = new DTO.CommercialContractServiceItemAssignedResource();
                        itemAssignedResource.Quantity = contractItem.QuantityChange;
                        itemAssignedResource.ResourceAssignDate = DateTime.Now;
                        itemAssignedResource.ResourceIsCustomProduct = contractItem.ResourceIsCustomProduct;
                        itemAssignedResource.ServiceItemId = contractItem.ServiceItemId;
                        itemAssignedResource.ArticleId = contractItem.ArticleId.Value;
                        itemAssignedResource.ResourceCode = resourceCode;

                        serviceAssignedResources.AssignedResources.Add(itemAssignedResource);
                    }
                }                
            }
            return serviceAssignedResources;
        }

        

        private DTO.CommercialContractEvasion ContractToEvasionEntity(ReadModel.CommercialContractEvasionDetails contractEvasion,int contractServiceId)
        {
            DTO.CommercialContractEvasion contractToEvasion = new DTO.CommercialContractEvasion
            {
                ContractId = contractEvasion.ContractId,
                EvasionDate = DateTime.Now,//(contract.ContractEffectiveDate.HasValue ? contract.ContractEffectiveDate.Value : DateTime.Now), //todo
                ServiceItemSubstitutions = null,
                ResourceAssignmentDatesKind = Aruba.Business.DTO.CommercialContractEvasionResourceAssignmentDatesKind.NotSpecified,
                VersionId = contractEvasion.ContractVersionId,
                SendMail = false

            };

            contractToEvasion.ServiceItemsToEvade = new List<DTO.ServiceItemToEvade>();
            if (contractToEvasion.ServiceItemsToEvade != null)
            {
                ReadModel.CommercialContractEvasionService contractService = contractEvasion.ContractServices.Where(x => x.ServiceId == contractServiceId).SingleOrDefault();
                if (contractService != null)
                {
                    ReadModel.CommercialContractEvasionServiceItem contractItem = contractService.Items.Where(x => x.ArticleId == 3215).OrderByDescending(x => x.ServiceItemId).FirstOrDefault();
                    if (contractItem != null)
                    {
                        DTO.ServiceItemToEvade itemToEvaded = new DTO.ServiceItemToEvade();
                        itemToEvaded.ServiceId = contractServiceId;
                        itemToEvaded.ServiceItemId = contractItem.ServiceItemId;

                        contractToEvasion.ServiceItemsToEvade.Add(itemToEvaded);
                    }

                    contractItem = contractService.Items.Where(x => x.ArticleId == 3214).SingleOrDefault();
                    if (contractItem != null)
                    {
                        DTO.ServiceItemToEvade itemToEvaded = new DTO.ServiceItemToEvade();
                        itemToEvaded.ServiceId = contractServiceId;
                        itemToEvaded.ServiceItemId = contractItem.ServiceItemId;

                        contractToEvasion.ServiceItemsToEvade.Add(itemToEvaded);
                    }
                }
            }

            return contractToEvasion;

        }

        private MessageBrokerResponse UpdateContract(ReadModel.CommercialContract contract, ReadModel.CommercialContractBasicInfo contractInfo, List<DTO.CommercialContractService> services, bool forceNewVersion)
        {
            DTO.CommercialContractUpdate updateContract = ContractToUpdateEntity(contract, contractInfo, services, forceNewVersion);
            return ExecuteWorkflow("Aruba.Workflow.Operator", "Aruba.Workflow.Operator.WFUpdateCommercialContract", updateContract, false);
        }

        private DTO.CommercialContractUpdate ContractToUpdateEntity(ReadModel.CommercialContract contract, ReadModel.CommercialContractBasicInfo contractInfo, List<DTO.CommercialContractService> services, bool forceNewVersion)
        {
            DTO.CommercialContractUpdate contractToUpdate = new DTO.CommercialContractUpdate
            {
                ContractId = contract.ContractId,
                ContractVersionId = contract.ContractVersionId,
                CompanyId = contract.CompanyId,
                BrandId = contract.BrandId,
                LoginId = contract.LoginId,
                ContractCode = contract.ContractCode,
                OfferCode = contract.OfferCode,
                ContractEmail = contract.ContractEmail,
                NegotiationInProgress = contract.NegotiationInProgress,
                RenewalFromCustomerArea = contract.RenewalFromCustomerArea,
                IsDraft = contract.IsDraft,
                IsDummy = contract.IsDummy,
                ContractDate = contract.ContractDate,
                ContractDurationMonth = contract.ContractDurationMonth,
                IsAutoRenew = contract.IsAutoRenew,
                RenewDurationMonth = contract.RenewDurationMonth,
                PaymentTermId = contract.PaymentTermId,
                OneTimePaymentTermId = contract.OneTimePaymentTermId,
                BillingTypeId = contract.BillingTypeId,
                BillingMonthlyFrequency = contract.BillingMonthlyFrequency,
                BillingNote = contract.BillingNote,
                SendMailToCustomer = contract.SendMailToCustomer,
                IsBillingBody = contract.IsBillingBody,
                IsBillingLocked = true, //fatturazione bloccata
                AccountingCode = contract.AccountingCode,
                ForceNewVersion = forceNewVersion,
                SalesOperatorAddressId = contract.SalesOperatorAddressId,
                ContractStamp = contractInfo.ContractStamp,
                IsBillingPostponed = contract.IsBillingPostponed,
                IsFlexible = contract.IsFlexible,
                OfferCodeCurrent = contract.OfferCodeCurrent,
                IdDocumento = contract.IdDocumento,
                CodiceCIG = contract.CodiceCIG,
                IsBillingManually=contract.IsBillingManually,
                ContractServices = services
            };

            contractToUpdate.Attachments = new List<DTO.CommercialContractAttachmentInfo>();
            if (contract.Attachments != null)
            {
                foreach (ReadModel.CommercialContractAttachmentInfo attachmentOriginal in contract.Attachments)
                {

                    DTO.CommercialContractAttachmentInfo attachmentUpdate = new DTO.CommercialContractAttachmentInfo();
                    attachmentUpdate.AttachmentId = attachmentOriginal.AttachmentId;
                    attachmentUpdate.InternalId = null;
                    attachmentUpdate.Filename = attachmentOriginal.Filename;
                    attachmentUpdate.InternalFilename = attachmentOriginal.InternalFilename;
                    attachmentUpdate.UploadDate = attachmentOriginal.UploadDate;
                    contractToUpdate.Attachments.Add(attachmentUpdate);
                }
            }

            contractToUpdate.Notes = new List<DTO.CommercialContractNote>();

            return contractToUpdate;

        }

        private DTO.CommercialContractService ServiceToUpdateEntity(ReadModel.CommercialContractService service)
        {
            DTO.CommercialContractService ContractServices = new DTO.CommercialContractService();
            ContractServices.ServiceId = service.ServiceId;
            ContractServices.Description = service.Description;
            ContractServices.Note = service.Note;
            ContractServices.HasPricesInItemsDetail = service.HasPricesInItemsDetail;
            ContractServices.PriceMonthly = service.PriceMonthly;
            ContractServices.PriceOneTime = service.PriceOneTime;
            ContractServices.Quantity = service.Quantity;
            ContractServices.ServiceArticleId = service.ServiceArticleId;
            ContractServices.ServiceType = (DTO.CommercialContractServiceType)((int)service.ServiceType);
            ContractServices.IsMetadataReady = service.IsMetadataReady;
            ContractServices.ServiceMetadataCollection = new List<DTO.CommercialContractServiceMetadataItem>();
            if (service.ServiceMetadataCollection != null)
            {
                foreach (var metadata in service.ServiceMetadataCollection)
                {
                    string value = metadata.Value;
                    if (value != null)
                    {
                        value = value.Trim(new[] { '\t', '\n', '\r', ' ' });
                        if (value.Length > 0 && metadata.Type.ToUpper() == ReadModel.Enums.MetadataDefinitionType.Password.ToString().ToUpper())
                        {
                            value = new Aruba.SecureString(value).SecureData;
                        }
                    }
                    else
                    {
                        value = "";
                    }
                    DTO.CommercialContractServiceMetadataItem metadataItem = new DTO.CommercialContractServiceMetadataItem
                    {
                        ContractServicesMetadataDefinitionId = metadata.ContractServicesMetadataDefinitionId,
                        Key = metadata.Key,
                        Value = value
                    };
                    ContractServices.ServiceMetadataCollection.Add(metadataItem);
                }
            }
            ContractServices.Items = new List<DTO.CommercialContractServiceItem>();
            if (service.Items != null)
            {

                foreach (ReadModel.CommercialContractServiceItem item in service.Items)
                {
                    DTO.CommercialContractServiceItem itemDTO = new DTO.CommercialContractServiceItem();

                    if (item.ArticleId == 3214) //tolto: && service.ServiceId==serviceOrginal.ServiceId - cambio solo il service che sto lavorando
                    {
                        itemDTO.ArticleId = 3215;
                        var articleDescriptions = technorailDal.ArubaTechnorailContext.USP_Articoli_GetDescrizione(itemDTO.ArticleId.ToString()).Where(x => x.IDArticolo == itemDTO.ArticleId).SingleOrDefault(); //ToDictionary(description => description.IDArticolo, description => description.DescrizioneArt).Select;
                        itemDTO.Description = articleDescriptions.DescrizioneArt;// "Gateway EDGE Avanzato";
                        itemDTO.ServiceItemId = null;
                        itemDTO.PriceMonthly = 0;
                        itemDTO.PriceOneTime = null;
                    }
                    else
                    {
                        itemDTO.ServiceItemId = item.ServiceItemId;
                        itemDTO.ArticleId = item.ArticleId;
                        itemDTO.Description = item.Description;
                        itemDTO.PriceMonthly = item.PriceMonthly;
                        itemDTO.PriceOneTime = item.PriceOneTime;
                    }
                    itemDTO.IsBaseConfig = item.IsBaseConfig;
                    itemDTO.ProductCode = item.ProductCode;
                    itemDTO.Quantity = item.Quantity;
                    //itemDTO.PriceMonthly = item.PriceMonthly;
                    //itemDTO.PriceOneTime = item.PriceOneTime;
                    itemDTO.IsBundle = item.IsBundle;
                    itemDTO.IsDiscountArticle = item.IsDiscountArticle;
                    itemDTO.IsMasterServiceArticle = item.IsMasterServiceArticle;
                    ContractServices.Items.Add(itemDTO);
                }

                /*ContractServices.Items = service.Items.Select(item => new DTO.CommercialContractServiceItem
                {
                    ServiceItemId = item.ServiceItemId,
                    ArticleId = item.ArticleId,
                    Description = item.Description,
                    IsBaseConfig = item.IsBaseConfig,
                    ProductCode = item.ProductCode,
                    Quantity = item.Quantity,
                    PriceMonthly = item.PriceMonthly,
                    PriceOneTime = item.PriceOneTime,
                    IsBundle = item.IsBundle,
                    IsDiscountArticle = item.IsDiscountArticle,
                    IsMasterServiceArticle = item.IsMasterServiceArticle
                }).ToList();*/
            }
            return ContractServices;
        }
        public override void Reverse()
        {

        }
        class DataSendResult
        {
            public bool Success { get; set; }
            public int ErrorCode { get; set; }
            public string ErrorDescription { get; set; }
        }

    }
}
