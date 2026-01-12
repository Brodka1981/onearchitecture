using System;
using System.Collections.Generic;
using System.Linq;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Operator.CommercialContract;
using Aruba.Workflow.Operator.CommercialContract.EditContract;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator
{
    public class OPUpdateCommercialContractFlexible : OperationBase<DTO.CommercialContractUpdate, ReadModel.CommercialContract, UpdateCommercialContractValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPUpdateCommercialContractFlexible(DTO.CommercialContractUpdate parameter) : base(parameter) { }

        private TECHNO_COMM_ReadModelInterface readModelInterface;
        private TECHNO_COMM_ModelInterface modelInterface;
        List<UpdateContractToFlexibleResult> operationResult = new List<UpdateContractToFlexibleResult>(); 
        public override void Run()
        {
            DTO.CommercialContractUpdate newContract = Parameter;
            string modifiedBy = UserContext.UserName;
            DateTime modifiedOn = DateTime.UtcNow;
            int par_contractId = newContract.ContractId.Value;
            string par_contractCode = newContract.ContractCode;
            int par_loginID = newContract.LoginId;
            modelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            readModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            var ccAttachmentHelper = new AttachmentHelper(readModelInterface, modelInterface);
            var ccCompositionHelper = new CompositionHelper(modelInterface);

            List<ReadModel.CommercialContractListContractsActiveResources> contractsToProcess = new List<ReadModel.CommercialContractListContractsActiveResources>();
            try
            {
                /* leggo la lista dei contratti correlati da portare a Flexible*/
                contractsToProcess = readModelInterface.GetContracsCodeActiveResourcesByLogin(par_loginID,par_contractCode);
                if (contractsToProcess != null)
                {
                    /* imposto i parametri per la chiamata all'updateContract */
                    ReadModel.CommercialContractBasicInfo contractInfo = new ReadModel.CommercialContractBasicInfo();
                    ReadModel.CommercialContract contractsToSetFlexible = new ReadModel.CommercialContract();
                    // controllo che tutti i contratti possano essere passati a flexible
                    bool isAllFlexibleValid = contractsToProcess.All(c => c.IsFlexibleValid);
                    int? contractID = 0;
                    if (isAllFlexibleValid)
                    {
                        foreach (ReadModel.CommercialContractListContractsActiveResources contractToUpdate in contractsToProcess.Where(contract => contract.IsFlexibleValid))
                        {
                            contractID = readModelInterface.GetCommercialContractId(contractToUpdate.ContractCode);
                            contractInfo = readModelInterface.GetCommercialContractBasicInfo(contractID.GetValueOrDefault(0));
                            if (contractInfo != null)
                            {
                                contractsToSetFlexible = readModelInterface.GetCommercialContract(contractInfo.ContractId);
                                MessageBrokerResponse result = UpdateContractToFlexible(contractsToSetFlexible, contractInfo);
                                AddOperationResult(contractsToSetFlexible, result);
                                if (!result.Success)
                                {
                                    throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_SET_TO_FLEXIBLE_FAILED.AddPar(contractToUpdate.ContractCode));
                                }
                            }
                            else
                            {
                                // contratto inesistente
                                throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_FLEXIBLE_CONTRACT_DOES_NOT_EXIST.AddPar(contractToUpdate.ContractCode));
                            }
                        }
                
                        /* Imposto l'update del contratto padre*/
                        var wfUpdate = new MessageBrokerResponse();
                        wfUpdate= ExecuteWorkflow("Aruba.Workflow.Operator", "Aruba.Workflow.Operator.WFUpdateCommercialContract", newContract, false);

                        if (wfUpdate.Success)
                            Result = new ReadModel.CommercialContract { ContractId = par_contractId};
                        else                            
                            throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_SET_TO_FLEXIBLE_FAILED.AddPar(newContract.ContractCode));
                    }
                    else
                    {
                        //non tutti i contratti possono essere passati a flexible
                        string contractNotValid = "";

                        foreach (ReadModel.CommercialContractListContractsActiveResources contract in contractsToProcess.Where(c=> !c.IsFlexibleValid))
                        {
                            contractNotValid+= "<br/>" + contract.ContractCode;
                        }
                        throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_FLEXIBLE_UNABLETOSETLIST.AddPar(contractNotValid));
                    }
                }
                else
                {
                    /*  nessun contratto correlato da portare a Flexible */
                    throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_FLEXIBLE_RELATEDLIST_EMPTY);
                    
                }

            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_FLEXIBLE_UPDATE_FAILED, e))
                {
                    SystemException = e
                };
            }
        }
        private MessageBrokerResponse UpdateContractToFlexible(ReadModel.CommercialContract contract, ReadModel.CommercialContractBasicInfo contractInfo)
        {
            DTO.CommercialContractUpdate updateToFlexibleRequest = ContractToUpdateEntity(contract, contractInfo);
            return ExecuteWorkflow("Aruba.Workflow.Operator", "Aruba.Workflow.Operator.WFUpdateCommercialContract", updateToFlexibleRequest, false);
        }

        private DTO.CommercialContractUpdate ContractToUpdateEntity(ReadModel.CommercialContract contract, ReadModel.CommercialContractBasicInfo contractInfo)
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
                IsDraft = false,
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
                SendMailToCustomer = true,
                IsBillingBody = contract.IsBillingBody,
                IsBillingLocked = true,
                AccountingCode = contract.AccountingCode,
                ForceNewVersion = false,
                SalesOperatorAddressId = contract.SalesOperatorAddressId,
                ContractStamp = contractInfo.ContractStamp,
                IsBillingPostponed = contract.IsBillingPostponed,
                IsFlexible = true,
                OfferCodeCurrent = contract.OfferCodeCurrent,
                IdDocumento = contract.IdDocumento,
                CodiceCIG = contract.CodiceCIG,
                IsBillingManually=contract.IsBillingManually
            };
            contractToUpdate.ContractServices = new List<DTO.CommercialContractService>();
            if (contract.ContractServices != null)
            {
                foreach (var service in contract.ContractServices)
                {
                    contractToUpdate.ContractServices.Add(ServiceToUpdateEntity(service));
                }
            }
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
                ContractServices.Items = service.Items.Select(item => new DTO.CommercialContractServiceItem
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
                }).ToList();
            }
            return ContractServices;
        }
        private void AddOperationResult(ReadModel.CommercialContract contract, MessageBrokerResponse result)
        {
            operationResult.Add(new UpdateContractToFlexibleResult            {
                ContractCode = contract.ContractCode,
                ContractId=contract.ContractId,
                SetFlexibleResult = result.Success,
                Error = result.ResultMessage
            });
        }
        class UpdateContractToFlexibleResult
        {
            public string ContractCode { get; set; }
            public int ContractId { get; set; }
            public bool SetFlexibleResult { get; set; }
            public string Error { get; set; }


        }

        public override void Reverse()
        {

        }
    }
}
