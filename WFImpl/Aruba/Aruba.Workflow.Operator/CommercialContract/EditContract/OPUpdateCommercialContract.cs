using System;
using System.Collections.Generic;
using System.Linq;
using System.Transactions;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.Workflow.Operator.CommercialContract;
using Aruba.Workflow.Operator.CommercialContract.EditContract;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator
{
    public class OPUpdateCommercialContract : OperationBase<DTO.CommercialContractUpdate, ReadModel.CommercialContract, UpdateCommercialContractValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPUpdateCommercialContract(DTO.CommercialContractUpdate parameter) : base(parameter) { }

        private TECHNO_COMM_ReadModelInterface readModelInterface;
        private TECHNO_COMM_ModelInterface modelInterface;
        public override void Run()
        {
            DTO.CommercialContractUpdate newContract = Parameter;
            string modifiedBy = UserContext.UserName;
            DateTime modifiedOn = DateTime.UtcNow;
            int contractId = newContract.ContractId.Value;

            modelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            readModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            var ccAttachmentHelper = new AttachmentHelper(readModelInterface, modelInterface);
            var ccCompositionHelper = new CompositionHelper(modelInterface);
            List<ReadModel.CommercialContractService> oldContractServices = readModelInterface.GetCommercialContractServices(contractId);
            try
            {
                using (var transaction = new TransactionScope())
                {

                    //verifico se la da scadenza è cambiata per valorizzare ForcedActivationDate
                    ReadModel.CommercialContract dbContract = readModelInterface.GetCommercialContract(newContract.ContractId.Value);
                    if (dbContract.ForcedActivationDate.HasValue) newContract.ForcedActivationDate = dbContract.ForcedActivationDate.Value;
                    if (dbContract.ContractExpirationDate.HasValue && newContract.ContractExpirationDate.HasValue && dbContract.ContractExpirationDate != newContract.ContractExpirationDate)
                    {
                        //calcolo la newContract.ForcedActivationDate
                        newContract.ForcedActivationDate = newContract.ContractExpirationDate.Value.AddMonths(-(int)newContract.ContractDurationMonth);
                    }
                    else {
                        if (newContract.ContractExpirationDate.HasValue && dbContract.ForcedActivationDate.HasValue)
                        {
                            DateTime ForcedActivationDate = newContract.ContractExpirationDate.Value.AddMonths(-(int)newContract.ContractDurationMonth);
                            if (ForcedActivationDate != newContract.ForcedActivationDate.GetValueOrDefault())
                            {
                                newContract.ForcedActivationDate = ForcedActivationDate;
                            }
                        }                             
                    }

                    DateTime? newExpirationDate = newContract.ForcedActivationDate.HasValue || dbContract.ForcedActivationDate.HasValue ? newContract.ContractExpirationDate.Value : GetNewExpirationDate(newContract);

                    //DateTime? newExpirationDate = GetNewExpirationDate(newContract);

                   // var isEqual = CheckContractDifferences(newContract, dbContract, newContract.ForceNewVersion);
                    int versionId = newContract.ContractVersionId?? 1;
                    //if (!isEqual)
                    //{
                        ReadModel.CommercialContractUpdateResult updateResult = modelInterface.UpdateCommercialContract(newContract, newExpirationDate, modifiedBy, modifiedOn);
                        versionId = updateResult.LastVersionId;

                        Dictionary<int, int> serviceMappings = updateResult.ContractMappings.Where(mapping => mapping.OldServiceId.HasValue)
                            .ToDictionary(mapping => mapping.OldServiceId.Value, mapping => mapping.NewServiceId.Value);

                        Dictionary<int, int> itemMappings = updateResult.ContractMappings.Where(mapping => mapping.OldServiceItemId.HasValue)
                            .ToDictionary(mapping => mapping.OldServiceItemId.Value, mapping => mapping.NewServiceItemId.Value);

                        // Allegati Fase 2 non devono essere modificati
                        // modelInterface.ClearCommercialContractAttachments(contractId);
                        List<ReadModel.CommercialContractServiceMetadataDefinition> allMetadataDefinitions = readModelInterface.GetCommercialContractServiceMetadataDefinitions();

                        if (newContract.ContractServices != null)
                        {
                            foreach (DTO.CommercialContractService service in newContract.ContractServices)
                            {
                                if (service.ServiceId.HasValue && serviceMappings.ContainsKey(service.ServiceId.Value))
                                {
                                    service.ServiceId = serviceMappings[service.ServiceId.Value];
                                }

                                int contractServiceId = modelInterface.SaveCommercialContractService(service, contractId, versionId, modifiedBy, modifiedOn);

                                foreach (DTO.CommercialContractServiceItem serviceItem in service.Items)
                                {
                                    if (serviceItem.ServiceItemId.HasValue && itemMappings.ContainsKey(serviceItem.ServiceItemId.Value))
                                    {
                                        serviceItem.ServiceItemId = itemMappings[serviceItem.ServiceItemId.Value];
                                    }

                                    modelInterface.SaveCommercialContractServiceItem(serviceItem, contractServiceId, modifiedBy, modifiedOn);
                                }
                                // save metadata
                          
                                PropagateCloudMetadata(newContract,service, contractServiceId, allMetadataDefinitions, serviceMappings);
                            }
                        }
                   
                        if (newContract.Notes != null)
                        {
                            ccCompositionHelper.SaveNotes(contractId, newContract.Notes, modifiedBy, modifiedOn);
                        }

                        //if (newContract.Attachments != null)
                        //{
                        //    foreach (DTO.CommercialContractAttachmentInfo attachment in newContract.Attachments)
                        //    {
                        //        ccAttachmentHelper.Save(contractId, newContract.ContractCode, attachment);
                        //    }
                        //}

                        var isMetadataPwdDeleted=ClearCommercialContractMetadataPassword(oldContractServices,newContract.ContractServices, serviceMappings);
                        if (isMetadataPwdDeleted)
                        {
                            modelInterface.ClearCommercialContractDetails(contractId, modifiedOn);
                        }
                    //} 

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
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_CONTRACTS_UPDATECONTRACT_FAILED, e))
                {
                    SystemException = e
                };
            }
        }
        private bool ClearCommercialContractMetadataPassword(List<ReadModel.CommercialContractService> oldContractServices, List<DTO.CommercialContractService> newContractServices, Dictionary<int, int> serviceMappings)
        {
            bool result = true;
            var contractServices = oldContractServices.Where(s => !newContractServices.Any(es => es.ServiceId == s.ServiceId));
            
            foreach (ReadModel.CommercialContractService service in contractServices)
            {
                if ((service.ServiceType == ReadModel.CommercialContractServiceType.Cloud || service.ServiceType == ReadModel.CommercialContractServiceType.ManagedServices) )
                {
                    try
                    {
                        ReadModel.CommercialContractServiceMetadata serviceMetadataItem =service.ServiceMetadataCollection.Where(p => p.Type.ToLower().Equals("password")).SingleOrDefault();
                        string trimmedValue = serviceMetadataItem != null ? serviceMetadataItem.Value.Trim(new[] { '\t', '\n', '\r', ' ' }) : "";
                        string metaDataKey = serviceMetadataItem != null ? serviceMetadataItem.Key.Trim() : "";
                        if (!string.IsNullOrWhiteSpace(trimmedValue)&&!trimmedValue.Equals("deleted"))
                        {
                            var delCerbero = CommercialContractUtilities.DeleteMetadataPassword(service.ServiceId, UserContext.CompanyID);
                            if (delCerbero.Success == false) {
                                throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CERBERO_DELETE_EXCEPTION);
                            }                        
                        }
                        
                    }
                    catch (WorkflowOperationException)
                    {
                        result = false;

                        throw;
                    }
                    catch (Exception e)
                    {
                        result = false;

                        throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_METADATADELETE_EXCEPTION, e))
                        {
                            SystemException = e
                        };
                    }
                }
            }
            return result;
        }
        private DateTime? GetNewExpirationDate(DTO.CommercialContractUpdate newContract)
        {
            ReadModel.CommercialContract currentContract = readModelInterface.GetCommercialContract(newContract.ContractId.Value);

            int? newDuration = newContract.ContractDurationMonth;
            int? newBillingTypeId = newContract.BillingTypeId;
            DateTime? newExpirationDate = null;

            var ccHelper = new CommercialContractHelpers();
            if (currentContract.ContractEffectiveDate.HasValue && newDuration.HasValue && newBillingTypeId.HasValue)
            {
                ReadModel.CommercialContractBillingType newBillingType = readModelInterface.GetCommercialContractBillingType(newBillingTypeId.Value);
                newExpirationDate = ccHelper.GetContractExpirationDate(currentContract.ContractEffectiveDate.Value, newDuration.Value, newBillingType.MonthlyFrequency,currentContract.IsFlexible, null);
            }

            return newExpirationDate;
        }
        private void PropagateCloudMetadata(DTO.CommercialContractUpdate contract,DTO.CommercialContractService service, int contractServiceId, List<ReadModel.CommercialContractServiceMetadataDefinition> allMetadataDefinitions, Dictionary<int, int> serviceMappings)
        {
            modelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            readModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            
            List<ReadModel.CommercialContractServiceMetadataDefinition> serviceMetadataDefinitions = GetMetadataDefinitionsForService(service, allMetadataDefinitions);
            if ((service.ServiceType == DTO.CommercialContractServiceType.Cloud || service.ServiceType == DTO.CommercialContractServiceType.ManagedServices) && serviceMetadataDefinitions.Count() > 0)
            {
                bool isMetadataValid = true;
                try {
                    foreach (ReadModel.CommercialContractServiceMetadataDefinition serviceMetadataItem in serviceMetadataDefinitions)
                    {
                        DTO.CommercialContractServiceMetadataItem metaDataItem = service.ServiceMetadataCollection.SingleOrDefault(x => x.Key == serviceMetadataItem.Key);
                        string trimmedValue = metaDataItem != null ? metaDataItem.Value.Trim(new[] { '\t', '\n', '\r', ' ' }) : "";
                        string metaDataKey = metaDataItem != null ? metaDataItem.Key.Trim() : "";


                        if (serviceMetadataItem.Type.ToLower() == "password" && string.IsNullOrWhiteSpace(trimmedValue) && !contract.IsDraft)
                        {
                            var serviceManager = new ServiceManager();
                            var loginService = serviceManager.GetLoginService();
                            var pendingRequestsResult = loginService.GeneratePassword(new ServiceReferences.LoginService.GeneratePasswordRequest() { PasswordType = ServiceReferences.LoginService.PasswordType.LOGIN });
                            if (pendingRequestsResult.Success)
                            {
                                var newPwd = new Aruba.SecureString(pendingRequestsResult.Value).SecureData;
                                trimmedValue = newPwd;
                                metaDataKey = serviceMetadataItem.Key;
                            }
                        }
                        if ((!serviceMetadataItem.Disabled && (serviceMetadataItem.Required || (serviceMetadataItem.Type.ToLower() == "password" && !contract.IsDraft))) && string.IsNullOrWhiteSpace(trimmedValue))
                        {
                            isMetadataValid = false;
                        }
                        if (!string.IsNullOrWhiteSpace(metaDataKey))
                        {

                            string pwdDecrypt = trimmedValue;
                            try
                            {
                                if (serviceMetadataItem.Type.ToLower() == "password" && !string.IsNullOrWhiteSpace(trimmedValue))
                                {
                                    var securePassword = new Aruba.SecureString { IsCrypted = true };
                                    securePassword.SecureData = pwdDecrypt;
                                    pwdDecrypt = securePassword.GetClearTextValue();
                                }
                            }
                            catch
                            {
                                pwdDecrypt = trimmedValue;
                            }

                            if (serviceMetadataItem.Type.ToLower() == "password" && !string.IsNullOrWhiteSpace(trimmedValue) && !trimmedValue.Equals("deleted") && !pwdDecrypt.Equals("deleted"))
                            {
                                //recupero la vecchia Password
                                string oldpassword = CommercialContractUtilities.GetMetadataPassword(contractServiceId, UserContext.CompanyID);
                                //genero la password su cerbero
                                var insCerbero = CommercialContractUtilities.CreateOrChangeMetadataPassword(contractServiceId, trimmedValue, oldpassword,UserContext.CompanyID);
                                if (insCerbero.Success == false)
                                {
                                    if (String.IsNullOrWhiteSpace(oldpassword))
                                    {
                                        throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CERBERO_INSERT_EXCEPTION);
                                    }
                                    else
                                    {
                                        throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CERBERO_CHANGE_EXCEPTION);
                                    }
                                }
                                else
                                {
                                    trimmedValue = "inserted";
                                }
                                //trimmedValue = insCerbero.Success ? "inserted" : string.Empty;
                            }
                            if (serviceMetadataItem.Type.ToLower() == "password" && !string.IsNullOrWhiteSpace(trimmedValue)) {

                                if (pwdDecrypt.Equals("deleted"))
                                {
                                    trimmedValue = "deleted";
                                }

                                if (pwdDecrypt.Equals("inserted"))
                                {
                                    trimmedValue = "inserted";
                                }

                            }


                            modelInterface.InsertCommercialContractServiceMetadata(contractServiceId, metaDataKey, trimmedValue);
                        }
                    }
                    // set isMetaDatReady only if is "Conferma Contratto" or value is changed 
                    if (!contract.IsDraft || service.IsMetadataReady!=isMetadataValid)//        if (isMetadataValid)
                    {
                        modelInterface.SetCommercialContractMetadataForServiceAsReady(contractServiceId, isMetadataValid);
                    }
                    if (contract.ForceNewVersion)
                    {
                        modelInterface.UpdateCommercialContractServiceMetadata(contractServiceId);
                    }
                }
                catch (WorkflowOperationException)
                {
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
