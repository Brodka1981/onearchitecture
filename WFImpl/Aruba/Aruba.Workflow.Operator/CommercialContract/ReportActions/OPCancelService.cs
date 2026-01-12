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
    public class OPCancelService : OperationBase<DTO.CancelServiceRequest, bool, NullWorkflowOperationValidator<DTO.CancelServiceRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPCancelService(DTO.CancelServiceRequest parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                var technoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);
                var technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
                var serviceManager = new ServiceManager();
                var cloudComputingService = serviceManager.GetCloudComputingService();

                using (var transaction = new TransactionScope())
                {
                    List<DTO.CommercialContractUpdatedResource> updatedResources = technoCommModelInterface.UpdateCommercialContractResourceStatusByServiceId(Parameter.ServiceId, CommercialContractServiceStatus.WaitingForDisable);

                    if (updatedResources.Any())
                    {
                        var activeResourcesResult = cloudComputingService.GetActiveResources(updatedResources.First().LoginID);

                        if (!activeResourcesResult.Success || activeResourcesResult.Value == null)
                        {
                            string message = ExceptionHelper.ExtractCloudComputingServiceExceptionMessage(activeResourcesResult.ResultMessage);
                            throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CANCELSERVICE_CLOUDRESOURCESFETCH.AddPar(message));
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
                            WebServiceResult result = cloudComputingService.DeleteCommercialContractService(new DeleteCommercialContractServiceRequest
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
                                throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CANCELSERVICE_CLOUDRESOURCESDELETE.AddPar(message));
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
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_CANCELSERVICE_EXCEPTION, e))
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