using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.CloudComputing;
using Aruba.Workflow.Operator.CommercialContract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Transactions;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Operator
{
    public class OPCancelItem : OperationBase<DTO.CancelItemRequest, bool, NullWorkflowOperationValidator<DTO.CancelItemRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPCancelItem(DTO.CancelItemRequest parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var serviceManager = new ServiceManager();
                var cloudComputingService = serviceManager.GetCloudComputingService();
                var technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
                var technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);

                using (var transaction = new TransactionScope())
                {
                    List<DTO.CommercialContractUpdatedResource> updatedResources = new List<DTO.CommercialContractUpdatedResource>();

                    foreach (int itemId in Parameter.ItemIds)
                    {
                        DTO.CommercialContractUpdatedResource resourceToDisable = technoCommModelInterface.UpdateCommercialContractResourceStatusByServiceItemId(itemId, CommercialContractServiceStatus.WaitingForDisable);
                        if (resourceToDisable != null && !updatedResources.Any(resource => resource.ResourceCode == resourceToDisable.ResourceCode))
                        {
                            updatedResources.Add(resourceToDisable);
                        }
                    }

                    if (updatedResources.Any())
                    {
                        var activeResourcesResult = cloudComputingService.GetActiveResources(updatedResources.First().LoginID);

                        if (!activeResourcesResult.Success || activeResourcesResult.Value == null)
                        {
                            string message = ExceptionHelper.ExtractCloudComputingServiceExceptionMessage(activeResourcesResult.ResultMessage);
                            throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CANCELITEM_CLOUDRESOURCESFETCH.AddPar(message));
                        }

                        IEnumerable<string> activeResources = activeResourcesResult.Value.Select(product => product.ResourceCode);
                        var resourcesToDisable = new List<string>();
                        var disabledResources = new List<string>();

                        foreach (string resourceToProcess in updatedResources.Select(updatedResource => updatedResource.ResourceCode))
                        {
                            if (activeResources.Contains(resourceToProcess))
                            {
                                resourcesToDisable.Add(resourceToProcess);
                            }
                            else
                            {
                                disabledResources.Add(resourceToProcess);
                            }
                        }

                        foreach (string disabledResource in disabledResources)
                        {
                            technoCommModelInterface.SaveCommercialContractResourceCodeStatus(disabledResource, CommercialContractServiceStatus.Disabled);
                        }

                        if (resourcesToDisable.Any())
                        {
                            WebServiceResult result = cloudComputingService.ChangeCommercialContractService(new ChangeCommercialContractServiceRequest
                            {
                                ContractServiceID = technoCommReadModelInterface.GetCommercialContractLastInvoicedService(Parameter.ServiceId).ContractServiceId,
                                ContractServiceArticleID = Parameter.ServiceArticleId,
                                ExistingResources = resourcesToDisable.Select(resourceCodeToDisable => new ExistingResource
                                {
                                    ResourceCode = resourceCodeToDisable,
                                    Quantity = 0
                                }).ToArray()
                            });

                            if (!result.Success)
                            {
                                string message = ExceptionHelper.ExtractCloudComputingServiceExceptionMessage(result.ResultMessage);
                                throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CANCELITEM_CLOUDRESOURCESDELETE.AddPar(message));
                            }
                        }
                    }

                    transaction.Complete();
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CANCELITEM_EXCEPTION, e))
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