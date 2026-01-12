using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Operator.CommercialContract;
using Aruba.Workflow.Operator.CommercialContract.EvadeContract;
using System;
using System.Collections.Generic;
using System.Transactions;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator
{
    public class OPInsertContractServiceMetadata : OperationBase<DTO.CommercialContractServiceMetadataCollection, bool, InsertContractServiceMetadataValidator>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPInsertContractServiceMetadata(DTO.CommercialContractServiceMetadataCollection parameter) : base(parameter) { }

        //private TECHNO_COMM_ReadModelInterface readModelInterface;
        private TECHNO_COMM_ModelInterface modelInterface;
        public override void Run()
        {
            try
            {
                modelInterface = new TECHNO_COMM_ModelInterface(UserContext);

                using (var transation = new TransactionScope())
                {
                    foreach (var serviceMetadata in Parameter.ServiceMetadataCollection)
                    {
                        foreach (var metadataItem in serviceMetadata.MetadataItems)
                        {
                            string trimmedValue = null;
                            if (metadataItem.Value != null)
                            {
                                trimmedValue = metadataItem.Value.Trim(new[] { '\t', '\n', '\r', ' ' });
                            }


                            if (metadataItem.Key.ToLower() == "password")
                            {
                                //recupero la vecchia Password
                                string oldpassword = CommercialContractUtilities.GetMetadataPassword(serviceMetadata.ServiceId, UserContext.CompanyID);

                                if (!string.IsNullOrWhiteSpace(trimmedValue))
                                {

                                    //genero la password su cerbero
                                    var insCerbero = CommercialContractUtilities.CreateOrChangeMetadataPassword(serviceMetadata.ServiceId, trimmedValue, oldpassword, UserContext.CompanyID);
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
                                else
                                {
                                    if (!string.IsNullOrEmpty(oldpassword))
                                    {
                                        var delCerbero = CommercialContractUtilities.DeleteMetadataPassword(serviceMetadata.ServiceId, UserContext.CompanyID);
                                        if (delCerbero.Success == false)
                                        {
                                            throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CERBERO_CLEARPWD_EXCEPTION);
                                        }
                                        else
                                        {
                                            trimmedValue = string.Empty;
                                        }
                                        //trimmedValue = delCerbero.Success ? string.Empty : "inserted";
                                    }
                                    else
                                    {
                                        trimmedValue = string.Empty;
                                    }
                                }
                            }

                            modelInterface.InsertCommercialContractServiceMetadata(serviceMetadata.ServiceId, metadataItem.Key, trimmedValue);
                        }

                        modelInterface.SetCommercialContractMetadataForServiceAsReady(serviceMetadata.ServiceId, serviceMetadata.IsMetadataReady);
                    }

                    transation.Complete();
                }

                Result = true;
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
  

        /*private List<ReadModel.CommercialContractServiceMetadataDefinition> GetMetadataDefinitionsForService(DTO.CommercialContractService service, List<ReadModel.CommercialContractServiceMetadataDefinition> allMetadataDefinitions)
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
        }*/
        public override void Reverse()
        {
        }
    }
}