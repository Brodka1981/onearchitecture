using System;
using System.Linq;
using System.Transactions;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Operator.CommercialContract;
using Aruba.Workflow.Operator.CommercialContract.EditContract;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using System.Collections.Generic;

namespace Aruba.Workflow.Operator
{
    public class OPInsertCommercialContract : OperationBase<DTO.CommercialContract, ReadModel.CommercialContract, InsertCommercialContractValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPInsertCommercialContract(DTO.CommercialContract parameter) : base(parameter) { }
        private TECHNO_COMM_ReadModelInterface readModelInterface;
        private TECHNO_COMM_ModelInterface modelInterface;
        public override void Run()
        {
            DTO.CommercialContract contract = Parameter;
            string createdBy = UserContext.UserName;
            DateTime createdOn = DateTime.UtcNow;

            modelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            readModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            var ccAttachmentHelper = new AttachmentHelper(readModelInterface, modelInterface);
            var ccCompositionHelper = new CompositionHelper(modelInterface);
            List<ReadModel.CommercialContractServiceMetadataDefinition> allMetadataDefinitions = readModelInterface.GetCommercialContractServiceMetadataDefinitions();

            try
            {
                using (var transaction = new TransactionScope())
                {
                    int contractId = modelInterface.InsertCommercialContract(contract, createdBy, createdOn);
                    int versionId = 1;
                    if (contract.ContractServices != null)
                    {
                        foreach (DTO.CommercialContractService service in contract.ContractServices)
                        {
                            service.ServiceId = null;
                            int contractServiceId = modelInterface.SaveCommercialContractService(service, contractId, versionId, createdBy, createdOn);

                            foreach (DTO.CommercialContractServiceItem serviceItem in service.Items)
                            {
                                serviceItem.ServiceItemId = null;
                                modelInterface.SaveCommercialContractServiceItem(serviceItem, contractServiceId, createdBy, createdOn);
                            }
                            // save metadata
                            PropagateCloudMetadata(service, contractServiceId, allMetadataDefinitions);
                        }
                    }

                    //if (contract.Notes != null)
                    //{
                    //    ccCompositionHelper.SaveNotes(contractId, contract.Notes, createdBy, createdOn);
                    //}

                    if (contract.Attachments != null)
                    {
                        foreach (DTO.CommercialContractAttachmentInfo attachment in contract.Attachments)
                        {
                            ccAttachmentHelper.Save(contractId, contract.ContractCode, attachment);
                        }
                    }

                    Result = new ReadModel.CommercialContract { ContractId = contractId, ContractVersionId = versionId };

                    transaction.Complete();
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_CONTRACTS_INSERTCONTRACT_FAILED, e))
                {
                    SystemException = e
                };
            }
        }
        private void PropagateCloudMetadata(DTO.CommercialContractService service, int contractServiceId, List<ReadModel.CommercialContractServiceMetadataDefinition> allMetadataDefinitions)
        {
            modelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            readModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);

            List<ReadModel.CommercialContractServiceMetadataDefinition> serviceMetadataDefinitions = GetMetadataDefinitionsForService(service, allMetadataDefinitions);

            if ((service.ServiceType == DTO.CommercialContractServiceType.Cloud || service.ServiceType == DTO.CommercialContractServiceType.ManagedServices) && serviceMetadataDefinitions.Count() > 0)
            {
                    bool isMetadataValid = true;
                try
                {
                    foreach (ReadModel.CommercialContractServiceMetadataDefinition serviceMetadataItem in serviceMetadataDefinitions)
                    {
                        DTO.CommercialContractServiceMetadataItem metaDataItem = service.ServiceMetadataCollection.SingleOrDefault(x => x.Key == serviceMetadataItem.Key);
                        string trimmedValue = metaDataItem != null ? metaDataItem.Value.Trim(new[] { '\t', '\n', '\r', ' ' }) : "";
                        string metaDataKey = metaDataItem != null ? metaDataItem.Key.Trim() : "";
                        if ((!serviceMetadataItem.Disabled && (serviceMetadataItem.Required || serviceMetadataItem.Type.ToLower() == "password")) && string.IsNullOrWhiteSpace(trimmedValue))
                        {
                            isMetadataValid = false;
                        }

                        if (!string.IsNullOrWhiteSpace(metaDataKey))
                        {
                            if (serviceMetadataItem.Type.ToLower() == "password" && !string.IsNullOrWhiteSpace(trimmedValue))
                            {
                                //genero la password su cerbero
                                var insCerbero = CommercialContractUtilities.CreateOrChangeMetadataPassword(contractServiceId, trimmedValue, null, UserContext.CompanyID);
                                if (insCerbero.Success == false)
                                {
                                    throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CERBERO_INSERT_EXCEPTION);
                                }
                                else
                                {
                                    trimmedValue = "inserted";
                                }
                                //trimmedValue = insCerbero.Success ? "inserted": string.Empty;
                            }
                            modelInterface.InsertCommercialContractServiceMetadata(contractServiceId, metaDataKey, trimmedValue);
                        }
                    }

                    // if (isMetadataValid)
                    // {
                    modelInterface.SetCommercialContractMetadataForServiceAsReady(contractServiceId, isMetadataValid);
                    // }

                }
                catch (WorkflowOperationException) {
                    throw;
                }
                catch (Exception e)
                {
                    throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_METADATAINSERT_EXCEPTION, e))
                    {
                        SystemException = e
                    };                   
                }              
            }
        }
        private List<ReadModel.CommercialContractServiceMetadataDefinition> GetMetadataDefinitionsForService(DTO.CommercialContractService service, List<ReadModel.CommercialContractServiceMetadataDefinition> allMetadataDefinitions)
        {
            List<ReadModel.CommercialContractServiceMetadataDefinition> serviceMetadataDefinitions = new List<ReadModel.CommercialContractServiceMetadataDefinition>();
            ReadModel.TechnorailArticleInfo serviceArticleInfo = readModelInterface.GetArticleInfo(service.ServiceArticleId);
            foreach (ReadModel.CommercialContractServiceMetadataDefinition metadataDefinition in allMetadataDefinitions)
            {
                if (!metadataDefinition.ServiceArticleId.HasValue)
                {
                    if (!metadataDefinition.SubCategoryId.HasValue)
                    {
                        if (!metadataDefinition.CategoryId.HasValue)
                        {
                            if (!metadataDefinition.ServiceTypeId.HasValue)
                            {
                                serviceMetadataDefinitions.Add(metadataDefinition);
                            }
                            else if (metadataDefinition.ServiceTypeId.Value == (int)service.ServiceType)
                            {
                                serviceMetadataDefinitions.Add(metadataDefinition);
                            }
                        }
                        else if (metadataDefinition.CategoryId.Value == serviceArticleInfo.CategoryId)
                        {
                            serviceMetadataDefinitions.Add(metadataDefinition);
                        }
                    }
                    else if (metadataDefinition.SubCategoryId.Value == serviceArticleInfo.SubCategoryId)
                    {
                        serviceMetadataDefinitions.Add(metadataDefinition);
                    }
                }
                else if (metadataDefinition.ServiceArticleId.Value == service.ServiceArticleId)
                {
                    serviceMetadataDefinitions.Add(metadataDefinition);
                }
            }

            return serviceMetadataDefinitions;
        }

        public override void Reverse()
        {

        }
    }
}