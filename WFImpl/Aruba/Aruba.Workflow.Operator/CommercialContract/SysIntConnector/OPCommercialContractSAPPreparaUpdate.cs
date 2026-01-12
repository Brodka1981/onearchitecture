using System;
using System.Collections.Generic;
using System.Linq;
using System.Transactions;
using Aruba.Business.DTO;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.WebApi.Operator.Controllers.CommercialContract;
using Aruba.Workflow.Operator.CommercialContract;
using Aruba.Workflow.Operator.CommercialContract.EditContract;
using DTO = Aruba.Business.DTO;
using ExceptionHelper = Aruba.Workflow.Operator.CommercialContract.ExceptionHelper;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator
{
    public class OPCommercialContractSAPPreparaUpdate : OperationBase<DTO.CommercialContractSAPPreparaUpdate, ReadModel.CommercialContract, NullWorkflowOperationValidator<DTO.CommercialContractSAPPreparaUpdate>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPCommercialContractSAPPreparaUpdate(DTO.CommercialContractSAPPreparaUpdate parameter) : base(parameter) { }

        private TECHNO_COMM_ReadModelInterface readModelInterface;
        private TECHNO_COMM_ModelInterface modelInterface;
        private SAPDataMappingHelper SAPDataMappingHelper;


        public override void Run()
        {
            DTO.CommercialContractSAPPreparaUpdate contractToUpdate = Parameter;
            DTO.CommercialContractUpdate newContract = new DTO.CommercialContractUpdate();
            modelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            readModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);

            SAPDataMappingHelper = new SAPDataMappingHelper(readModelInterface);
            var ccAttachmentHelper = new AttachmentHelper(readModelInterface, modelInterface);
            var ccCompositionHelper = new CompositionHelper(modelInterface);
            
            newContract = SAPDataMappingHelper.GetParsedData<DTO.CommercialContractSAPPreparaUpdate, DTO.CommercialContractUpdate>(JsonSerializer.ObjectToString<CommercialContractSAPPreparaUpdate>(contractToUpdate));


            string modifiedBy = UserContext.UserName;
            DateTime modifiedOn = DateTime.UtcNow;
            int contractId = newContract.ContractId.Value;

            

            List<ReadModel.CommercialContractService> oldContractServices = readModelInterface.GetCommercialContractServices(contractId);
            try
            {
                using (var transaction = new TransactionScope())
                {
                    //la data scadenza rimane la stessa                 
                    DateTime? newExpirationDate = newContract.ContractExpirationDate;

                    ReadModel.CommercialContractUpdateResult updateResult = modelInterface.UpdateCommercialContract(newContract, newExpirationDate, modifiedBy, modifiedOn);
                    int versionId = updateResult.LastVersionId;

                    Dictionary<int, int> serviceMappings = updateResult.ContractMappings.Where(mapping => mapping.OldServiceId.HasValue)
                        .ToDictionary(mapping => mapping.OldServiceId.Value, mapping => mapping.NewServiceId.Value);

                    Dictionary<int, int> itemMappings = updateResult.ContractMappings.Where(mapping => mapping.OldServiceItemId.HasValue)
                        .ToDictionary(mapping => mapping.OldServiceItemId.Value, mapping => mapping.NewServiceItemId.Value);

                    // TODO Note e Allegati Fase 1 non devono essere modificati
                    //modelInterface.ClearCommercialContractAttachments(contractId);
                    List<ReadModel.CommercialContractServiceMetadataDefinition> allMetadataDefinitions = readModelInterface.GetCommercialContractServiceMetadataDefinitions();

                    if (newContract.ContractServices != null)
                    {
                        foreach (DTO.CommercialContractService service in newContract.ContractServices)
                        {
                            // cerco la posizione di riferimento 
                            CommercialContractSAPService newService = new CommercialContractSAPService();

                            if (service.ServiceId.HasValue)
                            {
                                newService = contractToUpdate.newContractServices.Where(serv => serv.ServiceId == service.ServiceId).FirstOrDefault();
                                                              
                            }

                            if (service.ServiceId.HasValue && serviceMappings.ContainsKey(service.ServiceId.Value))
                            {
                                service.ServiceId = serviceMappings[service.ServiceId.Value];
                            }

                            int contractServiceId = modelInterface.SaveCommercialContractService(service, contractId, versionId, modifiedBy, modifiedOn);

                            foreach (DTO.CommercialContractServiceItem serviceItem in service.Items)
                            {
                                int? originalServiceItemID = null;

                                if (serviceItem.ServiceItemId.HasValue && itemMappings.ContainsKey(serviceItem.ServiceItemId.Value))
                                {
                                    serviceItem.ServiceItemId = itemMappings[serviceItem.ServiceItemId.Value];
                                    originalServiceItemID = newService.Items.Where(servItem => servItem.IdPosizioneSAP == serviceItem.IdPosizioneSAP).FirstOrDefault().OriginalServiceItemID;
                                }
                                else
                                {
                                    // cerco la posizione di riferimento per aggiornare il previousServiceItemID solo se viene dallo split e quindi è nuovo
                                    if (newService != null && service.ServiceId.HasValue && !serviceItem.ServiceItemId.HasValue)
                                    {
                                        if (!(serviceItem.PriceMonthly.GetValueOrDefault(0) == 0 && serviceItem.PriceOneTime.GetValueOrDefault(0) != 0 
                                            && newService.Items.Where(servItem => servItem.IdPosizioneSAP == serviceItem.IdPosizioneSAP).FirstOrDefault().OriginalServiceItemID.GetValueOrDefault(0) == 0))
                                        {
                                            originalServiceItemID = newService.Items.Where(servItem => servItem.IdPosizioneSAP == serviceItem.IdPosizioneSAPRif).FirstOrDefault().OriginalServiceItemID;
                                        }
                                    }
                                }
                                modelInterface.SaveCommContractsSAPServiceItem(serviceItem,contractServiceId, modifiedBy, modifiedOn, originalServiceItemID);
                                //CommContractsSAP_ServiceItemToEvade
                            }
                            // save metadata


                        }
                    }
                    // TODO Note e Allegati Fase 1 non devono essere modificati
                    //if (newContract.Notes != null)
                    //{
                    //    ccCompositionHelper.SaveNotes(contractId, newContract.Notes, modifiedBy, modifiedOn);
                    //}

                    //if (newContract.Attachments != null)
                    //{
                    //    foreach (DTO.CommercialContractAttachmentInfo attachment in newContract.Attachments)
                    //    {
                    //        ccAttachmentHelper.Save(contractId, newContract.ContractCode, attachment);
                    //    }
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

       
        public override void Reverse()
        {
            
        }
    }
}
