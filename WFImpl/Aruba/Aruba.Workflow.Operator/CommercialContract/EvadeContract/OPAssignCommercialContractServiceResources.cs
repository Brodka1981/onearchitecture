using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.CloudComputing;
using Aruba.Workflow.Operator.CommercialContract;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Transactions;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator
{
    public class OPAssignCommercialContractServiceResources : OperationBase<DTO.CommercialContractServiceAssignedResources, bool, NullWorkflowOperationValidator<DTO.CommercialContractServiceAssignedResources>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPAssignCommercialContractServiceResources(DTO.CommercialContractServiceAssignedResources parameter) : base(parameter) { }

        public override void Run()
        {
            DTO.CommercialContractServiceAssignedResources resources = Parameter;

            var technorailReadModel = new TECHNO_COMM_ReadModelInterface(UserContext);
            var technorailModel = new TECHNO_COMM_ModelInterface(UserContext);
            var ccEvasionHelper = new EvasionHelper();

            try
            {
                string customProductSpecialResourceCode = ConfigurationManager.AppSettings["ContractCloudServiceCustomProductSpecialResourceCode"].ToStringEx("0-0000");
                string productCloudResourceCodeInactive = ConfigurationManager.AppSettings["ContractCloudServiceProductCloudResourceCodeInactive"].ToStringEx("9999-9999");

                using (var transaction = new TransactionScope())
                {
                    ReadModel.CommercialContractEvasion contract = technorailReadModel.GetCommercialContractEvasion(Parameter.ContractId, Parameter.ContractVersionId);

                    ReadModel.CommercialContractEvasionService contractService = contract.ContractServices.Single(service => service.ServiceId == resources.ContractServiceId);
                    IEnumerable<DTO.CommercialContractServiceItemAssignedResource> assignedResources = resources.AssignedResources.Where(assignedResource => contractService.Items.Any(item => item.ServiceItemId == assignedResource.ServiceItemId && !item.IsDiscountArticle && (item.IsAdded || item.IsUpgraded)));

                    List<DTO.CommercialContractServiceItemAssignedResource> resourcesToAssign = new List<DTO.CommercialContractServiceItemAssignedResource>();
                    List<DTO.CommercialContractServiceItemAssignedResource> resourcesToReset = new List<DTO.CommercialContractServiceItemAssignedResource>();

                    foreach (DTO.CommercialContractServiceItemAssignedResource resource in assignedResources)
                    {
                        if (resource.ResourceAssignDate.HasValue)
                        {
                            resource.ResourceAssignDate = resource.ResourceAssignDate.Value.Date;
                        }

                        technorailModel.UpdateCommercialContractServiceItemResource(resource.ServiceItemId, resource.ResourceCode, resource.ResourceAssignDate, resource.ResourceIsCustomProduct);

                        ReadModel.CommercialContractEvasionServiceItem resourceItem = contractService.Items.Single(item => item.ServiceItemId == resource.ServiceItemId);
                        if (resource.ResourceCode != resourceItem.ResourceCode && !string.IsNullOrWhiteSpace(resourceItem.ResourceCode) && resourceItem.ResourceCode != customProductSpecialResourceCode && resourceItem.ResourceCode != productCloudResourceCodeInactive)
                        {
                            resourcesToReset.Add(new DTO.CommercialContractServiceItemAssignedResource
                            {
                                ArticleId = resourceItem.ArticleId.Value,
                                Quantity = resourceItem.ResultQuantity,
                                ResourceAssignDate = resourceItem.ResourceAssignDate,
                                ResourceCode = resourceItem.ResourceCode,
                                ResourceIsCustomProduct = resourceItem.ResourceIsCustomProduct,
                                ServiceItemId = resourceItem.ServiceItemId
                            });
                        }
                        if (!string.IsNullOrWhiteSpace(resource.ResourceCode) && resource.ResourceCode != customProductSpecialResourceCode && resource.ResourceCode != productCloudResourceCodeInactive)
                        {
                            resourcesToAssign.Add(resource);
                        }
                    }

                    List<DTO.CommercialContractServiceItemAssignedResource> groupedResourcesToAssign = ccEvasionHelper.PrepareAssignedResourceGroups(resourcesToAssign);
                    foreach (DTO.CommercialContractServiceItemAssignedResource groupedResource in groupedResourcesToAssign)
                    {
                        var resourcesToGroup = new List<DTO.CommercialContractServiceItemAssignedResource>();

                        IEnumerable<DTO.CommercialContractServiceItemAssignedResource> evadedResources = assignedResources.Where(resource => resource.ArticleId == groupedResource.ArticleId && resource.ResourceCode == groupedResource.ResourceCode);
                        IEnumerable<ReadModel.CommercialContractEvasionServiceItem> otherResources = contractService.Items.Where(item => item.ArticleId.HasValue && item.ArticleId.Value == groupedResource.ArticleId && item.ResourceCode == groupedResource.ResourceCode
                            && !evadedResources.Any(resource => resource.ServiceItemId == item.ServiceItemId) && !resourcesToReset.Any(itemToReset => itemToReset.ServiceItemId == item.ServiceItemId));

                        resourcesToGroup.AddRange(evadedResources);
                        resourcesToGroup.AddRange(otherResources.Select(resource => new DTO.CommercialContractServiceItemAssignedResource
                        {
                            ArticleId = resource.ArticleId.Value,
                            Quantity = resource.ResultQuantity,
                            ResourceAssignDate = resource.ResourceAssignDate,
                            ResourceCode = resource.ResourceCode,
                            ResourceIsCustomProduct = resource.ResourceIsCustomProduct,
                            ServiceItemId = resource.ServiceItemId
                        }));

                        ccEvasionHelper.GroupAssignedResources(groupedResource, resourcesToGroup);
                    }

                    List<DTO.CommercialContractServiceItemAssignedResource> groupedResourcesToReset = ccEvasionHelper.PrepareAssignedResourceGroups(resourcesToReset);
                    foreach (DTO.CommercialContractServiceItemAssignedResource groupedResource in groupedResourcesToReset)
                    {
                        List<DTO.CommercialContractServiceItemAssignedResource> resourcesToGroup = resourcesToReset.Where(resource => resource.ArticleId == groupedResource.ArticleId && resource.ResourceCode == groupedResource.ResourceCode).ToList();
                        ccEvasionHelper.GroupAssignedResources(groupedResource, resourcesToGroup);
                    }

                    ContractualResource[] contractualResourcesToAssign = groupedResourcesToAssign.Select(groupedResource => new ContractualResource
                    {
                        ArticleID = groupedResource.ArticleId,
                        ResourceCode = groupedResource.ResourceCode,
                        TotalQuantity = groupedResource.Quantity,
                        ValidityBeginDate = groupedResource.ResourceAssignDate,
                        ValidityEndDate = null
                    }).ToArray();
                    ContractualResource[] contractualResourcesToReset = groupedResourcesToReset.Select(item => new ContractualResource
                    {
                        ArticleID = item.ArticleId,
                        ResourceCode = item.ResourceCode,
                        TotalQuantity = item.Quantity,
                        ValidityBeginDate = item.ResourceAssignDate,
                        ValidityEndDate = DateTime.Now.Date
                    }).ToArray();

                    foreach (ContractualResource contractualResource in contractualResourcesToAssign)
                    {
                        technorailModel.SaveCommercialContractResourceCodeStatus(contractualResource.ResourceCode, CommercialContractServiceStatus.Active);
                    }

                    if (contractualResourcesToAssign.Length > 0 || contractualResourcesToReset.Length > 0)
                    {
                        var serviceManager = new ServiceManager();
                        CloudComputingSoapClient cloudComputingService = serviceManager.GetCloudComputingService();
                        // if (contractualResourcesToReset.Length > 0) --> if (contractualResourcesToReset.Length > 0 and !contract.IsFlexible)
                        if (contractualResourcesToReset.Length > 0 && !contract.IsFlexible)
                        {
                            WebServiceResult callResult = cloudComputingService.SetContractualResources(resources.LoginId, contractualResourcesToReset);
                            if (!callResult.Success)
                            {
                                throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_RESOURCESASSIGN_CLOUDRESOURCESSET.AddPar(callResult.ResultCode, callResult.ResultMessage));
                            }
                        }
                        //if (contractualResourcesToAssign.Length > 0) --> if (contractualResourcesToAssign > 0 and !contract.IsFlexible)
                        if (contractualResourcesToAssign.Length > 0 && !contract.IsFlexible)
                        {
                            WebServiceResult callResult = cloudComputingService.SetContractualResources(resources.LoginId, contractualResourcesToAssign);
                            if (!callResult.Success)
                            {
                                throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_RESOURCESASSIGN_CLOUDRESOURCESSET.AddPar(callResult.ResultCode, callResult.ResultMessage));
                            }
                        }
                    }

                    transaction.Complete();
                }

                Result = true;
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_RESOURCESASSIGN_EXCEPTION, e))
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