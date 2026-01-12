using System;
using System.Collections.Generic;
using System.Linq;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Workflow.Operator.CommercialContract;

namespace Aruba.Workflow.Operator
{

    public class OPMigrateContractExpired : OperationBase<DTO.WFAutoRenewExpiringContracts_Request, ReadModel.WFAutoRenewExpiringContracts_Response, NullWorkflowOperationValidator<DTO.WFAutoRenewExpiringContracts_Request>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPMigrateContractExpired(DTO.WFAutoRenewExpiringContracts_Request parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                Result = new ReadModel.WFAutoRenewExpiringContracts_Response();

                int daysInAdvance = 0; //default
                string uniqueContextCode="";
                if (Parameter.daysInAdvance != null) daysInAdvance = (int)Parameter.daysInAdvance;
                if (Parameter.uniqueContextCode != null) uniqueContextCode = Parameter.uniqueContextCode;

                DateTime? dateLowerLimit = null;
                var dateUpperLimit = DateTime.Now.AddDays(daysInAdvance);

                var technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
               
                List<ReadModel.CommercialContractExpiringInfo> contractsToProcess = technoCommReadModelInterface.GetCommercialContractsExpiredWithMigrationPending(dateLowerLimit, dateUpperLimit, false, null);
                List<ReadModel.CommercialContractExpiringInfo> contractsToFinalize = new List<ReadModel.CommercialContractExpiringInfo>();
                foreach (ReadModel.CommercialContractExpiringInfo contractToMigrate in contractsToProcess.Where(contract => contract.HasPendingMigration))
                {
                    MessageBrokerResponse result = MigrateContract(contractToMigrate);

                    AddMigrationResult(contractToMigrate, result);

                   /* if (result.Success) // in this case migration also renews contract so we also add info about successful renew
                    {
                       contractsToFinalize.Add(contractToMigrate);
                        AddMigrationResult(contractToMigrate, result);
                    }*/
                }
                /* Ogni contratto correttamente migrato viene riportato in bozza */
              /*  ReadModel.CommercialContractBasicInfo contractInfo = new ReadModel.CommercialContractBasicInfo();
                ReadModel.CommercialContract contractsToSetDraft = new ReadModel.CommercialContract();
                int? contractID = 0;

                foreach (ReadModel.CommercialContractExpiringInfo contractToDraft in contractsToFinalize)
                {
                    contractID = technoCommReadModelInterface.GetCommercialContractId(contractToDraft.ContractCode);
                    contractInfo = technoCommReadModelInterface.GetCommercialContractBasicInfo(contractID.GetValueOrDefault(0));
                    if (contractInfo != null) {
                        contractsToSetDraft = technoCommReadModelInterface.GetCommercialContract(contractInfo.ContractId);
                        MessageBrokerResponse result = SetToDraftContract(contractsToSetDraft,contractInfo);

                        AddMigrationResult(contractToDraft, result);
                    }
                }
                */
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_CONTRACTS_AUTORENEWEXPIRINGCONTRACTSA_FAILED, e))
                {
                    SystemException = e
                };
            }
        }

        private MessageBrokerResponse SetToDraftContract(ReadModel.CommercialContract contract,ReadModel.CommercialContractBasicInfo contractInfo)
        {
          DTO.CommercialContractUpdate setToDraftRequest = ContractToUpdateEntity(contract, contractInfo);
            return ExecuteWorkflow("Aruba.Workflow.Operator", "Aruba.Workflow.Operator.WFCommercialContractChangeToDraft", setToDraftRequest, false);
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
                IsDraft = true,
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
                IsBillingLocked = contract.IsBillingLocked,
                AccountingCode = contract.AccountingCode,
                ForceNewVersion = false,
                SalesOperatorAddressId = contract.SalesOperatorAddressId,
                ContractStamp = contractInfo.ContractStamp,
                IsBillingPostponed = contract.IsBillingPostponed,
                IsFlexible = contract.IsFlexible,
                OfferCodeCurrent = contract.OfferCodeCurrent,
                IdDocumento = contract.IdDocumento,
                CodiceCIG = contract.CodiceCIG,
                IsBillingManually=contract.IsBillingManually
            };
            contractToUpdate.ContractServices = new List<DTO.CommercialContractService>();
            if (contract.ContractServices != null) {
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
            ContractServices.ServiceMetadataCollection= new List<DTO.CommercialContractServiceMetadataItem>();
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
                ContractServices.Items=service.Items.Select(item => new DTO.CommercialContractServiceItem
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
        private void AddOperationResult(ReadModel.CommercialContractExpiringInfo contract, MessageBrokerResponse result)
        {
            Result.ContractsProcessed.Add(new ReadModel.WFAutoRenewExpiringContracts_Response_ContractProcessed
            {
                ContractCode = contract.ContractCode,
                RenewResult = result.Success,
                ExpiringDate = contract.ExpiringDate,
                Error = result.ResultMessage
            });
        }

        private MessageBrokerResponse MigrateContract(ReadModel.CommercialContractExpiringInfo contract)
        {
            var migrationRequest = new DTO.MigrateCommercialContractRequest
            {
                ContractCode = contract.ContractCode,
                MigrateWithAutoRenew = false
            };

            return ExecuteWorkflow("Aruba.Workflow.Operator", "Aruba.Workflow.Operator.WFMigrateContract", migrationRequest, false);
        }

        private void AddMigrationResult(ReadModel.CommercialContractExpiringInfo contract, MessageBrokerResponse result)
        {
            Result.ContractMigrationsProcessed.Add(new ReadModel.WFAutoRenewExpiringContracts_Response_ContractMigrationProcessed
            {
                ContractCode = contract.ContractCode,
                Error = !result.Success ? string.Format("{0} - {1}", result.Error.Message, result.Error.SystemException.ToStringEx()) : null,
                Success = result.Success
            });
        }

        public override void Reverse()
        {
        }
    }
}