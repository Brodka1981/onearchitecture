using System;
using System.Collections.Generic;
using System.Linq;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using ReadModel = Aruba.Business.ReadModel;
using DTO = Aruba.Business.DTO;
using System.Configuration;

namespace Aruba.WebApi.Operator.Controllers.CommercialContract
{
    public class CommercialContractEvasionValidator
    {
        private readonly TECHNO_COMM_ReadModelInterface readModel;

        public CommercialContractEvasionValidator(UserContext userContext)
        {
            readModel = new TECHNO_COMM_ReadModelInterface(userContext);
        }

        public ReadModel.CommercialContractEvasionResult ValidateEvasion(DTO.CommercialContractEvasion contractEvasion)
        {
            if (contractEvasion == null)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_GENERIC_INVALIDREQUEST);
            }

            if (contractEvasion.ContractId < 1)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTEVASION_CONTRACTNOTSPECIFIED);
            }

            if (contractEvasion.VersionId < 1)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTEVASION_VERSIONNOTSPECIFIED);
            }

            if (contractEvasion.ServiceItemsToEvade == null)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTEVASION_SERVICEITEMSNOTSPECIFIED);
            }

            ReadModel.CommercialContractEvasion contractEvasionData = readModel.GetCommercialContractEvasion(contractEvasion.ContractId, contractEvasion.VersionId);
            if (contractEvasionData == null)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_CONTRACTS_CONTRACTEVASION_DOES_NOT_EXIST);
            }

            if (contractEvasion.ServiceItemsToEvade.Any(itemToEvade => !contractEvasionData.ContractServices.Where(contractService => contractService.ServiceId == itemToEvade.ServiceId).SelectMany(contractService => contractService.Items).Any(contractItem => contractItem.ServiceItemId == itemToEvade.ServiceItemId)
                || contractEvasionData.ContractServices.Where(contractService => contractService.ServiceId == itemToEvade.ServiceId).SelectMany(contractService => contractService.Items).Any(contractItem => contractItem.ServiceItemId == itemToEvade.ServiceItemId && !contractItem.CanEvade)))
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTEVASION_SERVICEITEMNOTALLOWED);
            }

            foreach (ReadModel.CommercialContractEvasionService deletedService in contractEvasionData.ContractServices.Where(contractService => contractService.IsDeleted && contractEvasion.ServiceItemsToEvade.Any(itemToEvade => itemToEvade.ServiceId == contractService.ServiceId)))
            {
                if (deletedService.Items.Any(deletedItem => !contractEvasion.ServiceItemsToEvade.Any(itemToEvade => itemToEvade.ServiceItemId == deletedItem.ServiceItemId)))
                {
                    throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTEVASION_PARTIALEVASIONNOTALLOWED);
                }
            }

            IEnumerable<ReadModel.CommercialContractMultiOrderInfo> renewMultiOrders = readModel.GetCommercialContractMultiOrders(contractEvasion.ContractId).MultiOrders.Where(multiOrder => multiOrder.RequestSavingTypeId.HasValue
                && (multiOrder.RequestSavingTypeId == ReadModel.Enums.CommContractsRequestSavingType.Renew || multiOrder.RequestSavingTypeId == ReadModel.Enums.CommContractsRequestSavingType.ForcedRenew));

            // prevent evasion of upgrade if contract has renew order unpaid (and therefore unevaded)
            // if in such case upgrade would be evaded then it would cause problem with future renews (causing wrong competenza dates in Items table)
            if (renewMultiOrders.Any(multiOrder => !multiOrder.Canceled && !multiOrder.IsFullyEvaded))
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTEVASION_RENEWEVASIONPENDING);
            }

            List<ReadModel.CommercialContractEvasionDedicatedServerActivationValidationResult> dedicatedServersActivationValidationResult = ValidateDedicatedServers(contractEvasionData, contractEvasion.ServiceItemsToEvade);
            List<ReadModel.CommercialContractEvasionColocationActivationValidationResult> colocationsActivationValidationResult = ValidateColocations(contractEvasionData, contractEvasion.ServiceItemsToEvade);

            List<ReadModel.CommercialContractEvasionCloudServiceActivationValidationResult> cloudServicesActivationValidationResult = new List<ReadModel.CommercialContractEvasionCloudServiceActivationValidationResult>();
            List<ReadModel.CommercialContractEvasionManagedServicesActivationValidationResult> managedServicesActivationValidationResult = new List<ReadModel.CommercialContractEvasionManagedServicesActivationValidationResult>();

            List<ReadModel.CommercialContractEvasionServicesFlexibleValidationResult> servicesFlexibleValidationResult = new List<ReadModel.CommercialContractEvasionServicesFlexibleValidationResult>();

            if (!contractEvasionData.IsFlexible)
            {
                cloudServicesActivationValidationResult = ValidateClouds(contractEvasionData, contractEvasion.ServiceItemsToEvade);
                managedServicesActivationValidationResult = ValidateManagedServices(contractEvasionData, contractEvasion.ServiceItemsToEvade);
            }
            else {
                servicesFlexibleValidationResult = ValidateServicesFlexible(contractEvasionData, contractEvasion);               
            }
            
            List<ReadModel.CommercialContractAssignedResourceAvailabilityValidationResult> resourcesValidationResult = ValidateResourceAvailability(contractEvasionData);
            List<ReadModel.CommercialContractManagedAssignedResourceAvailabilityValidationResult> resourcesManagedValidationResult = ValidateResourceManagedAvailability(contractEvasionData);

            List<ReadModel.CommercialContractEvasionCloudServiceMetadataValidationResult> metadataValidationResult = ValidateMetadataDefinitions(contractEvasionData, contractEvasion.ServiceItemsToEvade.Select(serviceToEvade => serviceToEvade.ServiceId).ToList());
            List<ReadModel.CommercialContractEvasionManagedServicesMetadataValidationResult> metadataManagedValidationResult = ValidateMetadataManagedDefinitions(contractEvasionData, contractEvasion.ServiceItemsToEvade.Select(serviceToEvade => serviceToEvade.ServiceId).ToList());

            List<ReadModel.CommercialContractEvasionServiceItemEvasionDateValidationResult> evasionDateValidationResult = ValidateEvasionDate(contractEvasionData, contractEvasion.ServiceItemsToEvade, contractEvasion.EvasionDate);
            List<ReadModel.CommercialContractEvasionPriceValidationResult> evasionPricesValidationResult = new List<ReadModel.CommercialContractEvasionPriceValidationResult>();// ValidateEvasionPrices(contractEvasionData, contractEvasion.ServiceItemsToEvade, contractEvasion.EvasionDate);
            List<ReadModel.CommercialContractResourceAssignmentEvasionDateValidationResult> resourceAssignmentEvasionDatesValidationResult = new List<ReadModel.CommercialContractResourceAssignmentEvasionDateValidationResult>();

            if (contractEvasion.ResourceAssignmentDatesKind == DTO.CommercialContractEvasionResourceAssignmentDatesKind.NotSpecified)
            {
                resourceAssignmentEvasionDatesValidationResult = ValidateResourceAssignmentEvasionDates(contractEvasionData, contractEvasion.ServiceItemsToEvade, contractEvasion.EvasionDate);
            }

            return new ReadModel.CommercialContractEvasionResult
            {
                IsSuccess = dedicatedServersActivationValidationResult.Count == 0
                    && cloudServicesActivationValidationResult.Count == 0
                    && managedServicesActivationValidationResult.Count ==0
                    && resourcesValidationResult.Count == 0
                    && resourcesManagedValidationResult.Count == 0
                    && metadataValidationResult.Count == 0
                    && metadataManagedValidationResult.Count ==0
                    && evasionDateValidationResult.Count == 0
                    && evasionPricesValidationResult.Count == 0
                    && colocationsActivationValidationResult.Count == 0
                    && resourceAssignmentEvasionDatesValidationResult.Count == 0
                    && servicesFlexibleValidationResult.Count == 0,
                ValidationResult = new ReadModel.CommercialContractEvasionValidationResult
                {
                    DedicatedServersActivationResult = dedicatedServersActivationValidationResult,
                    ColocationsActivationResult = colocationsActivationValidationResult,
                    CloudServicesActivationResult = cloudServicesActivationValidationResult,
                    CloudResourcesAvailabilityResult = resourcesValidationResult,
                    CloudServicesMetadataResult = metadataValidationResult,
                    ManagedServicesActivationResult=managedServicesActivationValidationResult,
                    ManagedServicesResourcesAvailabilityResult=resourcesManagedValidationResult,
                    ManagedServicesMetadataResult=metadataManagedValidationResult,
                    ServiceItemsEvasionDateResult = evasionDateValidationResult,
                    EvasionPricesResult = evasionPricesValidationResult,
                    ResourceAssignmentsEvasionDateResult = resourceAssignmentEvasionDatesValidationResult,
                    ServicesFlexibleEvasionResult= servicesFlexibleValidationResult                    
                }
            };
        }

        private List<ReadModel.CommercialContractEvasionServiceItemEvasionDateValidationResult> ValidateEvasionDate(ReadModel.CommercialContractEvasion contract, List<DTO.ServiceItemToEvade> serviceItemsToEvade, DateTime evasionDate)
        {
            evasionDate = evasionDate.Date;

            if (contract.ContractEffectiveDate.HasValue && contract.ContractEffectiveDate > evasionDate || evasionDate > DateTime.Now.Date)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTEVASION_EVASIONDATENOTEFFECTIVE);
            }

            var result = new List<ReadModel.CommercialContractEvasionServiceItemEvasionDateValidationResult>();

            IEnumerable<ReadModel.CommercialContractEvasionService> servicesToValidate = contract.ContractServices.Where(service => serviceItemsToEvade.Any(serviceItem => serviceItem.ServiceId == service.ServiceId));
            foreach (ReadModel.CommercialContractEvasionService service in servicesToValidate)
            {
                IEnumerable<ReadModel.CommercialContractEvasionServiceItem> serviceItemsToValidate = service.Items.Where(serviceItem => serviceItemsToEvade.Any(serviceItemToEvade => serviceItemToEvade.ServiceItemId == serviceItem.ServiceItemId));

                foreach (ReadModel.CommercialContractEvasionServiceItem serviceItem in serviceItemsToValidate)
                {
                    DateTime? minimalEvasionDate = serviceItem.PreviousEvasionDate ?? service.ActivationDate;

                    if (minimalEvasionDate.HasValue && evasionDate < minimalEvasionDate.Value)
                    {
                        result.Add(new ReadModel.CommercialContractEvasionServiceItemEvasionDateValidationResult
                        {
                            ContractServiceId = service.ServiceId,
                            ContractServiceName = service.Description,
                            ContractServiceItemId = serviceItem.ServiceItemId,
                            ContractServiceItemName = serviceItem.Description,
                            MinimalEvasionDate = minimalEvasionDate.Value
                        });
                    }
                }
            }

            return result;
        }

        private List<ReadModel.CommercialContractEvasionPriceValidationResult> ValidateEvasionPrices(ReadModel.CommercialContractEvasion contract, List<DTO.ServiceItemToEvade> serviceItemsToEvade, DateTime evasionDate)
        {
            var result = new List<ReadModel.CommercialContractEvasionPriceValidationResult>();

            DateTime serviceExpirationDate = readModel.GetCommercialContractEvasionServiceExpirationDate(contract, evasionDate);
            List<ReadModel.CommercialContractEvasionOrderItem> evasionOrderItems = readModel.GetCommercialContractEvasionOrderItems(contract.ContractId, contract.ContractVersionId, evasionDate, serviceExpirationDate);
            bool includeAdjustments = !contract.PaymentTermIsAnticipated;

            List<int> serviceItemIdsToEvade = serviceItemsToEvade.Select(itemToEvade => itemToEvade.ServiceItemId).ToList();
            List<int> orderIdsToEvade = evasionOrderItems.Where(orderItem => serviceItemIdsToEvade.Contains(orderItem.ContractItemId)).Select(orderItem => orderItem.OrderId).Distinct().ToList();

            foreach (int orderId in orderIdsToEvade)
            {
                List<ReadModel.CommercialContractEvasionOrderItem> orderItems = evasionOrderItems.Where(orderItem => orderItem.OrderId == orderId).ToList();
                List<ReadModel.CommercialContractEvasionOrderItem> orderItemsNotEvaded = orderItems.Where(orderItem => !orderItem.IsEvaded).ToList();
                List<ReadModel.CommercialContractEvasionOrderItem> orderItemsToEvade = orderItemsNotEvaded.Where(orderItem => serviceItemIdsToEvade.Contains(orderItem.ContractItemId)).ToList();
                List<ReadModel.CommercialContractEvasionOrderItem> orderItemsLeft = orderItemsNotEvaded.Where(orderItem => !serviceItemIdsToEvade.Contains(orderItem.ContractItemId)).ToList();

                bool isNegativeAmountDelivered = orderItemsToEvade.Sum(orderItem => (includeAdjustments && orderItem.IsAdjusted) ? orderItem.AdjustedPrice.Value : orderItem.Price) < 0;
                bool isNegativeAmountLeft = orderItemsLeft.Sum(orderItem => (includeAdjustments && orderItem.IsAdjusted) ? orderItem.AdjustedPrice.Value : orderItem.Price) < 0;
                bool onlyDiscountsNotEvaded = !orderItemsNotEvaded.Any(orderItem => ((includeAdjustments && orderItem.IsAdjusted) ? orderItem.AdjustedPrice.Value : orderItem.Price) >= 0);
                bool isOneTimeOrder = !orderItems.Any(orderItem => orderItem.Duration > 0);

                if (!(orderItemsLeft.Count == 0 || onlyDiscountsNotEvaded) && (isNegativeAmountDelivered || isNegativeAmountLeft))
                {
                    ReadModel.CommercialContractEvasionService contractService = contract.ContractServices.Single(service => service.Items.Any(item => item.ServiceItemId == orderItems.First().ContractItemId));

                    result.Add(new ReadModel.CommercialContractEvasionPriceValidationResult
                    {
                        ContractServiceId = contractService.ServiceId,
                        ContractServiceName = contractService.Description,
                        IsNegativeAmountDelivered = isNegativeAmountDelivered,
                        IsNegativeAmountLeft = isNegativeAmountLeft,
                        IsOneTimeAmount = isOneTimeOrder
                    });
                }
            }

            return result;
        }

        private List<ReadModel.CommercialContractResourceAssignmentEvasionDateValidationResult> ValidateResourceAssignmentEvasionDates(ReadModel.CommercialContractEvasion contract, List<DTO.ServiceItemToEvade> serviceItemsToEvade, DateTime evasionDate)
        {
            evasionDate = evasionDate.Date;

            var result = new List<ReadModel.CommercialContractResourceAssignmentEvasionDateValidationResult>();

            IEnumerable<ReadModel.CommercialContractEvasionService> servicesToValidate = contract.ContractServices
                .Where(service => service.ServiceType == ReadModel.CommercialContractServiceType.Cloud && serviceItemsToEvade.Any(serviceItem => serviceItem.ServiceId == service.ServiceId));

            foreach (ReadModel.CommercialContractEvasionService service in servicesToValidate)
            {
                IEnumerable<ReadModel.CommercialContractEvasionServiceItem> serviceItemsToValidate = service.Items.Where(serviceItem => serviceItemsToEvade.Any(serviceItemToEvade => serviceItemToEvade.ServiceItemId == serviceItem.ServiceItemId));

                foreach (ReadModel.CommercialContractEvasionServiceItem serviceItem in serviceItemsToValidate)
                {
                    if (serviceItem.ResourceAssignDate.HasValue && serviceItem.ResourceAssignDate.Value > evasionDate)
                    {
                        result.Add(new ReadModel.CommercialContractResourceAssignmentEvasionDateValidationResult
                        {
                            ContractServiceId = service.ServiceId,
                            ContractServiceName = service.Description,
                            ContractServiceItemId = serviceItem.ServiceItemId,
                            ContractServiceItemName = serviceItem.Description
                        });
                    }
                }
            }

            return result;
        }

        private List<ReadModel.CommercialContractEvasionDedicatedServerActivationValidationResult> ValidateDedicatedServers(ReadModel.CommercialContractEvasion contract, List<DTO.ServiceItemToEvade> serviceItemsToEvade, ReadModel.CommercialContractServiceType serviceType)
        {
            var result = new List<ReadModel.CommercialContractEvasionDedicatedServerActivationValidationResult>();

            var dedicatedServerServices = contract.ContractServices.Where(service => service.ServiceType == serviceType
                && (service.IsAdded || service.IsUpgraded) && serviceItemsToEvade.Any(serviceItem => serviceItem.ServiceId == service.ServiceId));
            if (dedicatedServerServices.Any())
            {
                var dedicatedServerChecks = readModel.GetCommercialContractEvasionDedicatedServerCheck(contract, serviceItemsToEvade.Select(item => item.ServiceItemId).ToList(), serviceType);

                foreach (var service in dedicatedServerServices)
                {
                    foreach (var dedicatedServer in service.AssignedServices)
                    {
                        var primaryCheck = readModel.GetCommercialContractEvasionServiceValidationInfo(dedicatedServer.ServiceId);
                        var secondaryCheck = dedicatedServerChecks.SingleOrDefault(check => check.ContractServiceId == service.ServiceId && check.AssignedServiceId == dedicatedServer.ServiceId);

                        //bool isReady = !(string.IsNullOrWhiteSpace(primaryCheck.ServerDedicatiPosizioneArmadio) || !primaryCheck.AssegnazioneIPIDTabServizio.HasValue);
                        bool isReady = !string.IsNullOrWhiteSpace(primaryCheck.ServerName);
                        bool isValid = (secondaryCheck != null && secondaryCheck.IsActivationReady && secondaryCheck.IsServerValid
                            && secondaryCheck.IsSystemValid && secondaryCheck.IsBandwidthValid);

                        if (!isReady || !isValid)
                        {
                            result.Add(new ReadModel.CommercialContractEvasionDedicatedServerActivationValidationResult()
                            {
                                ContractServiceId = service.ServiceId,
                                ContractServiceName = service.Description,
                                AssignedServiceName = dedicatedServer.Name,
                                IsReady = isReady,
                                IsValid = isValid
                            });
                        }
                    }
                }
            }

            return result;
        }

        private List<ReadModel.CommercialContractEvasionDedicatedServerActivationValidationResult> ValidateDedicatedServers(ReadModel.CommercialContractEvasion contract, List<DTO.ServiceItemToEvade> serviceItemsToEvade)
        {
            return ValidateDedicatedServers(contract, serviceItemsToEvade, ReadModel.CommercialContractServiceType.DedicatedServer);
        }

        private List<ReadModel.CommercialContractEvasionColocationActivationValidationResult> ValidateColocations(ReadModel.CommercialContractEvasion contract, List<DTO.ServiceItemToEvade> serviceItemsToEvade)
        {
            return ValidateDedicatedServers(contract, serviceItemsToEvade, ReadModel.CommercialContractServiceType.Colocation).Select(result => new ReadModel.CommercialContractEvasionColocationActivationValidationResult
            {
                ContractServiceId = result.ContractServiceId,
                ContractServiceName = result.ContractServiceName,
                AssignedServiceName = result.AssignedServiceName,
                IsReady = result.IsReady,
                IsValid = result.IsValid
            }).ToList();
        }

        private List<ReadModel.CommercialContractEvasionCloudServiceActivationValidationResult> ValidateClouds(ReadModel.CommercialContractEvasion contract, int contractServiceId)
        {
            List<ReadModel.CommercialContractEvasionService> contractServices = contract.ContractServices.Where(service => service.ServiceId == contractServiceId).ToList();

            return ValidateClouds(contractServices);
        }

        private List<ReadModel.CommercialContractEvasionCloudServiceActivationValidationResult> ValidateClouds(ReadModel.CommercialContractEvasion contract,
            List<DTO.ServiceItemToEvade> serviceItemsToEvade)
        {
            Dictionary<int, List<int>> serviceItemsToEvadeDict = new Dictionary<int, List<int>>();
            List<ReadModel.CommercialContractEvasionService> contractServices = new List<ReadModel.CommercialContractEvasionService>();

            if (serviceItemsToEvade != null)
            {
                serviceItemsToEvadeDict = serviceItemsToEvade.ToLookup(serviceToEvade => serviceToEvade.ServiceId)
                    .ToDictionary(key => key.Key, value => value.Select(serviceToEvade => serviceToEvade.ServiceItemId).ToList());
                contractServices = contract.ContractServices.Where(service => serviceItemsToEvadeDict.ContainsKey(service.ServiceId)).ToList();
            }

            return ValidateClouds(contractServices, serviceItemsToEvadeDict);
        }

        private List<ReadModel.CommercialContractEvasionCloudServiceActivationValidationResult> ValidateClouds(List<ReadModel.CommercialContractEvasionService> contractServices, Dictionary<int, List<int>> serviceItemsToEvadeDict = null)
        {
            var result = new List<ReadModel.CommercialContractEvasionCloudServiceActivationValidationResult>();

            foreach (var service in contractServices)
            {
                if (service.ServiceType == ReadModel.CommercialContractServiceType.Cloud && (service.IsAdded || service.IsUpgraded))
                {
                    var itemsNotActivated = service.Items.Where(item => (serviceItemsToEvadeDict == null || serviceItemsToEvadeDict[service.ServiceId].Select(serviceItemId => serviceItemId).Contains(item.ServiceItemId))
                            && !item.IsDiscountArticle
                            && (item.IsAdded || item.IsUpgraded)
                            && (!item.ResourceIsCustomProduct.HasValue || string.IsNullOrWhiteSpace(item.ResourceCode) || !item.ResourceAssignDate.HasValue
                                || item.AvailableResources.Any(resource => resource.Code == item.ResourceCode && resource.IsCreationPending)
                                || item.IsAdded && !item.AvailableResources.Any(resource => resource.Code == item.ResourceCode))).ToList();

                    if (itemsNotActivated.Count > 0)
                    {
                        foreach (var item in itemsNotActivated)
                        {
                            result.Add(new ReadModel.CommercialContractEvasionCloudServiceActivationValidationResult()
                            {
                                ContractServiceId = service.ServiceId,
                                ContractServiceName = service.Description,
                                AssignedServiceName = item.Description
                            });
                        }
                    }
                }
            }

            return result;
        }

        private List<ReadModel.CommercialContractEvasionServicesFlexibleValidationResult> ValidateServicesFlexible(ReadModel.CommercialContractEvasion contractEvasionData, DTO.CommercialContractEvasion contractEvasion)
        {
            var result = new List<ReadModel.CommercialContractEvasionServicesFlexibleValidationResult>();

            foreach (ReadModel.CommercialContractEvasionService service in contractEvasionData.ContractServices)
            {
                foreach (ReadModel.CommercialContractEvasionServiceItem item in service.Items)
                {

                    if (contractEvasion.ServiceItemsToEvade.Where(x => x.ServiceItemId == item.ServiceItemId).Count() == 0 && !item.IsEvaded)
                    {
                        result.Add(new ReadModel.CommercialContractEvasionServicesFlexibleValidationResult()
                        {
                            ContractServiceId = service.ServiceId,
                            ContractServiceName = service.Description,
                            AssignedServiceName = item.Description
                        });
                    }
                }
            }

            return result;
        }

        public ReadModel.CommercialContractAssignServiceResourcesResult ValidateResourceAssignements(DTO.CommercialContractServiceAssignedResources contractServiceAssignedResources)
        {
            ReadModel.CommercialContractEvasion contractEvasionData = readModel.GetCommercialContractEvasion(contractServiceAssignedResources.ContractId, contractServiceAssignedResources.ContractVersionId);
            if (contractEvasionData == null)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_RESOURCESASSIGN_STATEINVALID);
            }

            ReadModel.CommercialContractEvasionService serviceToCheck = contractEvasionData.ContractServices.SingleOrDefault(service => service.ServiceId == contractServiceAssignedResources.ContractServiceId);
            if (serviceToCheck == null || !serviceToCheck.IsAdded && !serviceToCheck.IsUpgraded
                || contractServiceAssignedResources.AssignedResources.Any(assignedResource => !serviceToCheck.Items.Any(itemToCheck => itemToCheck.ServiceItemId == assignedResource.ServiceItemId) || serviceToCheck.Items.Any(itemToCheck => itemToCheck.ServiceItemId == assignedResource.ServiceItemId && !itemToCheck.CanEvade)))
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_RESOURCESASSIGN_SERVICEINVALID);
            }

            var itemsToCheck = new List<ReadModel.CommercialContractEvasionServiceItem>();
            foreach (ReadModel.CommercialContractEvasionServiceItem serviceItem in serviceToCheck.Items)
            {
                if (!serviceItem.IsDiscountArticle)
                {
                    DTO.CommercialContractServiceItemAssignedResource itemAssignedResource = contractServiceAssignedResources.AssignedResources.SingleOrDefault(resource => resource.ServiceItemId == serviceItem.ServiceItemId);
                    if (itemAssignedResource != null)
                    {
                        if (!serviceItem.IsAdded && serviceItem.ResourceCode != itemAssignedResource.ResourceCode)
                        {
                            throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_RESOURCESASSIGN_NOTALLOWED);
                        }

                        if (!serviceItem.IsAdded && !serviceItem.IsUpgraded && serviceItem.ResourceAssignDate.HasValue && itemAssignedResource.ResourceAssignDate.HasValue
                            && serviceItem.ResourceAssignDate.Value.Date != itemAssignedResource.ResourceAssignDate.Value.Date)
                        {
                            throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_RESOURCESASSIGN_NOTALLOWED);
                        }

                        serviceItem.ResourceCode = itemAssignedResource.ResourceCode;
                        serviceItem.ResourceAssignDate = itemAssignedResource.ResourceAssignDate.HasValue ? (DateTime?)itemAssignedResource.ResourceAssignDate.Value.Date : null;

                        itemsToCheck.Add(serviceItem);
                    }
                }
            }

            serviceToCheck.Items = itemsToCheck;

            List<ReadModel.CommercialContractEvasionCloudServiceActivationValidationResult> requirementValidationResult = ValidateClouds(contractEvasionData, serviceToCheck.ServiceId);
            List<ReadModel.CommercialContractAssignedResourceAvailabilityValidationResult> availabilityValidationResult = ValidateResourceAvailability(contractEvasionData, serviceToCheck.ServiceId);

            return new ReadModel.CommercialContractAssignServiceResourcesResult
            {
                IsSuccess = requirementValidationResult.Count == 0 && availabilityValidationResult.Count == 0,
                ValidationResult = new ReadModel.CommercialContractAssignServiceResourcesValidationResult
                {
                    ActivationResult = requirementValidationResult,
                    AvailabilityResult = availabilityValidationResult
                }
            };
        }

        public List<ReadModel.CommercialContractAssignedResourceAvailabilityValidationResult> ValidateResourceAvailability(ReadModel.CommercialContractEvasion contractEvasionData, int? contractServiceId = null)
        {
            if (contractEvasionData == null)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_CONTRACTS_CONTRACTEVASION_DOES_NOT_EXIST);
            }

            var result = new List<ReadModel.CommercialContractAssignedResourceAvailabilityValidationResult>();
            string cloudCustomProductSpecialResourceCode = ConfigurationManager.AppSettings["ContractCloudServiceCustomProductSpecialResourceCode"].ToStringEx("0-0000");
            string productCloudResourceCodeInactive = ConfigurationManager.AppSettings["ContractCloudServiceProductCloudResourceCodeInactive"].ToStringEx("9999-9999");
            
            List<string> contractResourceCodes = contractEvasionData.ContractServices.SelectMany(service => service.Items.Where(item => !string.IsNullOrWhiteSpace(item.ResourceCode) && item.ResourceCode != cloudCustomProductSpecialResourceCode && item.ResourceCode != productCloudResourceCodeInactive)
                .Select(item => item.ResourceCode)).ToList();
            List<ReadModel.CommercialContractEvasionUsedResourceCode> usedResources = readModel.GetCommercialContractEvasionUsedResourceCodes(contractResourceCodes, contractEvasionData.ContractId, contractEvasionData.ContractVersionId);

            var resourcesUsedOutsideContract = new List<string>();
            var resourcesUsedInContract = new List<ReadModel.CommercialContractEvasionUsedResourceCode>();
            var resourcesUsedInCurrentContractVersion = new List<ReadModel.CommercialContractEvasionUsedResourceCode>();

            foreach (ReadModel.CommercialContractEvasionUsedResourceCode usedResource in usedResources)
            {
                if (usedResource.ContractId == contractEvasionData.ContractId)
                {
                    resourcesUsedInContract.Add(usedResource);

                    if (usedResource.ContractVersionId == contractEvasionData.ContractVersionId)
                    {
                        resourcesUsedInCurrentContractVersion.Add(usedResource);
                    }
                }
                else
                {
                    resourcesUsedOutsideContract.Add(usedResource.ResourceCode);
                }
            }

            IEnumerable<ReadModel.CommercialContractEvasionService> cloudServices = contractEvasionData.ContractServices.Where(service => service.ServiceType == ReadModel.CommercialContractServiceType.Cloud);
            foreach (ReadModel.CommercialContractEvasionService service in cloudServices)
            {
                if ((service.IsAdded || service.IsUpgraded) && (!contractServiceId.HasValue || service.ServiceId == contractServiceId.Value))
                {
                    List<ReadModel.CommercialContractEvasionUsedResourceCode> resourcesUsedInCurrentServiceVersion = resourcesUsedInCurrentContractVersion.Where(resource => resource.ServiceId == service.ServiceId).ToList();
                    List<ReadModel.CommercialContractEvasionUsedResourceCode> resourcesUsedInPreviousServiceVersion = service.PreviousServiceId.HasValue
                        ? resourcesUsedInContract.Where(resource => resource.ServiceId == service.PreviousServiceId.Value).ToList()
                        : new List<ReadModel.CommercialContractEvasionUsedResourceCode>();

                    foreach (ReadModel.CommercialContractEvasionServiceItem serviceItem in service.Items)
                    {
                        if (serviceItem.ArticleId.HasValue && !serviceItem.IsDiscountArticle && serviceItem.IsAdded && !string.IsNullOrWhiteSpace(serviceItem.ResourceCode)
                            && serviceItem.ResourceCode != cloudCustomProductSpecialResourceCode && serviceItem.ResourceCode != productCloudResourceCodeInactive)
                        {
                            bool isUsedInCurrentContract;
                            bool isUsedInOtherContract;
                            List<string> currentContractServicesUsed = null;

                            if (resourcesUsedInCurrentServiceVersion.Any(res => res.ResourceCode == serviceItem.ResourceCode))
                            {
                                // resource is assigned to item present in current version of this service = available

                                isUsedInCurrentContract = false;
                                isUsedInOtherContract = false;
                            }
                            else if (service.PreviousServiceId.HasValue && resourcesUsedInPreviousServiceVersion.Any(res => res.ResourceCode == serviceItem.ResourceCode))
                            {
                                // resource is assigned to item present in previous version of this service = available

                                isUsedInCurrentContract = false;
                                isUsedInOtherContract = false;
                            }
                            else if (resourcesUsedInContract.Any(res => res.ResourceCode == serviceItem.ResourceCode))
                            {
                                // resource is assigned to item present in other service in this contract = unavailable

                                currentContractServicesUsed = resourcesUsedInCurrentContractVersion
                                    .Where(resource => resource.ResourceCode == serviceItem.ResourceCode && resource.ServiceId != service.ServiceId)
                                    .Select(resource => resource.ServiceDescription)
                                    .ToList();

                                isUsedInCurrentContract = currentContractServicesUsed.Count > 0;
                                isUsedInOtherContract = !isUsedInCurrentContract;
                            }
                            else if (resourcesUsedOutsideContract.Contains(serviceItem.ResourceCode))
                            {
                                // resource is assigned to item present in service in other contract = unavailable

                                isUsedInCurrentContract = false;
                                isUsedInOtherContract = true;
                            }
                            else
                            {
                                // resource is not present in any active contract = available

                                isUsedInCurrentContract = false;
                                isUsedInOtherContract = false;
                            }

                            if (isUsedInCurrentContract || isUsedInOtherContract)
                            {
                                var resourceServiceNames = new List<string>() { service.Description };
                                if (isUsedInCurrentContract)
                                {
                                    resourceServiceNames.AddRange(currentContractServicesUsed);
                                }

                                result.Add(new ReadModel.CommercialContractAssignedResourceAvailabilityValidationResult
                                {
                                    ResourceCode = serviceItem.ResourceCode,
                                    ContractServiceNames = resourceServiceNames,
                                    IsUsedInCurrentContract = isUsedInCurrentContract,
                                    IsUsedInOtherContract = isUsedInOtherContract
                                });
                            }
                        }
                    }
                }
            }

            return result;
        }

        private List<ReadModel.CommercialContractEvasionCloudServiceMetadataValidationResult> ValidateMetadataDefinitions(ReadModel.CommercialContractEvasion contractEvasionData, List<int> serviceIdsToEvade)
        {
            if (contractEvasionData == null)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_CONTRACTS_CONTRACTEVASION_DOES_NOT_EXIST);
            }

            var result = new List<ReadModel.CommercialContractEvasionCloudServiceMetadataValidationResult>();

            bool isValidServiceDescription;

            List<ReadModel.CommercialContractServiceMetadataDefinition> allMetadataDefinitions = readModel.GetCommercialContractServiceMetadataDefinitions();

            var contractServices = contractEvasionData.ContractServices.Where(service => serviceIdsToEvade.Contains(service.ServiceId) && service.ServiceType == ReadModel.CommercialContractServiceType.Cloud);
            foreach (ReadModel.CommercialContractEvasionService service in contractServices)
            {
                isValidServiceDescription = true;

                var metadataDefinitions = new List<ReadModel.CommercialContractServiceMetadataDefinition>();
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
                                    metadataDefinitions.Add(metadataDefinition);
                                }
                                else if (metadataDefinition.ServiceTypeId.Value == (int)service.ServiceType)
                                {
                                    metadataDefinitions.Add(metadataDefinition);
                                }
                            }
                            else if (metadataDefinition.CategoryId.Value == service.ServiceCategoryId)
                            {
                                metadataDefinitions.Add(metadataDefinition);
                            }
                        }
                        else if (metadataDefinition.SubCategoryId.Value == service.ServiceSubcategoryId)
                        {
                            metadataDefinitions.Add(metadataDefinition);
                        }
                    }
                    else if (metadataDefinition.ServiceArticleId.Value == service.ServiceArticleId)
                    {
                        metadataDefinitions.Add(metadataDefinition);
                    }
                }

                if (metadataDefinitions.Count > 0 && !service.IsMetadataReady)
                {
                    result.Add(new ReadModel.CommercialContractEvasionCloudServiceMetadataValidationResult
                    {
                        ContractServiceId = service.ServiceId,
                        ContractServiceName = service.Description
                    });
                    isValidServiceDescription = false;
                }

                if (!isValidServiceDescription)
                {
                    continue;
                }

                var requiredMetadataDefinitions = metadataDefinitions.Where(metadataDefinition => metadataDefinition.Required);
                List<int> requiredMetadataDefinitionsId = requiredMetadataDefinitions
                    .Select(metadataDefinition => metadataDefinition.ContractsMetadataDefinitionId)
                    .Except(service.ServiceMetadataCollection.Select(metadataDefinition => metadataDefinition.ContractServicesMetadataDefinitionId))
                    .ToList();

                if (requiredMetadataDefinitionsId.Count > 0)
                {
                    result.Add(new ReadModel.CommercialContractEvasionCloudServiceMetadataValidationResult
                    {
                        ContractServiceId = service.ServiceId,
                        ContractServiceName = service.Description
                    });
                    isValidServiceDescription = false;
                }

                if (!isValidServiceDescription)
                {
                    continue;
                }

                foreach (ReadModel.CommercialContractServiceMetadata serviceMetadata in service.ServiceMetadataCollection)
                {
                    if (requiredMetadataDefinitions.Any(definition => definition.ContractsMetadataDefinitionId == serviceMetadata.ContractServicesMetadataDefinitionId)
                        && string.IsNullOrWhiteSpace(serviceMetadata.Value))
                    {
                        result.Add(new ReadModel.CommercialContractEvasionCloudServiceMetadataValidationResult
                        {
                            ContractServiceId = service.ServiceId,
                            ContractServiceName = service.Description
                        });
                        isValidServiceDescription = false;

                        break;
                    }
                }
            }

            return result;
        }
        private List<ReadModel.CommercialContractEvasionManagedServicesActivationValidationResult> ValidateManagedServices(ReadModel.CommercialContractEvasion contract, int contractServiceId)
        {
            List<ReadModel.CommercialContractEvasionService> contractServices = contract.ContractServices.Where(service => service.ServiceId == contractServiceId).ToList();

            return ValidateManagedServices(contractServices);
        }

        private List<ReadModel.CommercialContractEvasionManagedServicesActivationValidationResult> ValidateManagedServices(ReadModel.CommercialContractEvasion contract,
            List<DTO.ServiceItemToEvade> serviceItemsToEvade)
        {
            Dictionary<int, List<int>> serviceItemsToEvadeDict = new Dictionary<int, List<int>>();
            List<ReadModel.CommercialContractEvasionService> contractServices = new List<ReadModel.CommercialContractEvasionService>();

            if (serviceItemsToEvade != null)
            {
                serviceItemsToEvadeDict = serviceItemsToEvade.ToLookup(serviceToEvade => serviceToEvade.ServiceId)
                    .ToDictionary(key => key.Key, value => value.Select(serviceToEvade => serviceToEvade.ServiceItemId).ToList());
                contractServices = contract.ContractServices.Where(service => serviceItemsToEvadeDict.ContainsKey(service.ServiceId)).ToList();
            }

            return ValidateManagedServices(contractServices, serviceItemsToEvadeDict);
        }

        private List<ReadModel.CommercialContractEvasionManagedServicesActivationValidationResult> ValidateManagedServices(List<ReadModel.CommercialContractEvasionService> contractServices, Dictionary<int, List<int>> serviceItemsToEvadeDict = null)
        {
            var result = new List<ReadModel.CommercialContractEvasionManagedServicesActivationValidationResult>();

            foreach (var service in contractServices)
            {
                if (service.ServiceType == ReadModel.CommercialContractServiceType.ManagedServices && (service.IsAdded || service.IsUpgraded))
                {
                    var itemsNotActivated = service.Items.Where(item => (serviceItemsToEvadeDict == null || serviceItemsToEvadeDict[service.ServiceId].Select(serviceItemId => serviceItemId).Contains(item.ServiceItemId))
                            && !item.IsDiscountArticle
                            && (item.IsAdded || item.IsUpgraded)
                            && (!item.ResourceIsCustomProduct.HasValue || string.IsNullOrWhiteSpace(item.ResourceCode) || !item.ResourceAssignDate.HasValue
                                || item.AvailableResources.Any(resource => resource.Code == item.ResourceCode && resource.IsCreationPending)
                                || item.IsAdded && !item.AvailableResources.Any(resource => resource.Code == item.ResourceCode))).ToList();

                    if (itemsNotActivated.Count > 0)
                    {
                        foreach (var item in itemsNotActivated)
                        {
                            result.Add(new ReadModel.CommercialContractEvasionManagedServicesActivationValidationResult()
                            {
                                ContractServiceId = service.ServiceId,
                                ContractServiceName = service.Description,
                                AssignedServiceName = item.Description
                            });
                        }
                    }
                }
            }

            return result;
        }
        public List<ReadModel.CommercialContractManagedAssignedResourceAvailabilityValidationResult> ValidateResourceManagedAvailability(ReadModel.CommercialContractEvasion contractEvasionData, int? contractServiceId = null)
        {
            if (contractEvasionData == null)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_CONTRACTS_CONTRACTEVASION_DOES_NOT_EXIST);
            }

            var result = new List<ReadModel.CommercialContractManagedAssignedResourceAvailabilityValidationResult>();
            string managedServicesCustomProductSpecialResourceCode = ConfigurationManager.AppSettings["ContractManagedServiceCustomProductSpecialResourceCode"].ToStringEx("0-0000");
            string productCloudResourceCodeInactive = ConfigurationManager.AppSettings["ContractCloudServiceProductCloudResourceCodeInactive"].ToStringEx("9999-9999");

            List<string> contractResourceCodes = contractEvasionData.ContractServices.SelectMany(service => service.Items.Where(item => !string.IsNullOrWhiteSpace(item.ResourceCode) && item.ResourceCode != managedServicesCustomProductSpecialResourceCode)
                .Select(item => item.ResourceCode)).ToList();
            List<ReadModel.CommercialContractEvasionUsedResourceCode> usedResources = readModel.GetCommercialContractEvasionUsedResourceCodes(contractResourceCodes, contractEvasionData.ContractId, contractEvasionData.ContractVersionId);

            var resourcesUsedOutsideContract = new List<string>();
            var resourcesUsedInContract = new List<ReadModel.CommercialContractEvasionUsedResourceCode>();
            var resourcesUsedInCurrentContractVersion = new List<ReadModel.CommercialContractEvasionUsedResourceCode>();

            foreach (ReadModel.CommercialContractEvasionUsedResourceCode usedResource in usedResources)
            {
                if (usedResource.ContractId == contractEvasionData.ContractId)
                {
                    resourcesUsedInContract.Add(usedResource);

                    if (usedResource.ContractVersionId == contractEvasionData.ContractVersionId)
                    {
                        resourcesUsedInCurrentContractVersion.Add(usedResource);
                    }
                }
                else
                {
                    resourcesUsedOutsideContract.Add(usedResource.ResourceCode);
                }
            }

            IEnumerable<ReadModel.CommercialContractEvasionService> managedServices = contractEvasionData.ContractServices.Where(service => service.ServiceType == ReadModel.CommercialContractServiceType.ManagedServices);
            foreach (ReadModel.CommercialContractEvasionService service in managedServices)
            {
                if ((service.IsAdded || service.IsUpgraded) && (!contractServiceId.HasValue || service.ServiceId == contractServiceId.Value))
                {
                    List<ReadModel.CommercialContractEvasionUsedResourceCode> resourcesUsedInCurrentServiceVersion = resourcesUsedInCurrentContractVersion.Where(resource => resource.ServiceId == service.ServiceId).ToList();
                    List<ReadModel.CommercialContractEvasionUsedResourceCode> resourcesUsedInPreviousServiceVersion = service.PreviousServiceId.HasValue
                        ? resourcesUsedInContract.Where(resource => resource.ServiceId == service.PreviousServiceId.Value).ToList()
                        : new List<ReadModel.CommercialContractEvasionUsedResourceCode>();

                    foreach (ReadModel.CommercialContractEvasionServiceItem serviceItem in service.Items)
                    {
                        if (serviceItem.ArticleId.HasValue && !serviceItem.IsDiscountArticle && serviceItem.IsAdded && !string.IsNullOrWhiteSpace(serviceItem.ResourceCode)
                            && serviceItem.ResourceCode != managedServicesCustomProductSpecialResourceCode && serviceItem.ResourceCode != productCloudResourceCodeInactive)
                        {
                            bool isUsedInCurrentContract;
                            bool isUsedInOtherContract;
                            List<string> currentContractServicesUsed = null;

                            if (resourcesUsedInCurrentServiceVersion.Any(res => res.ResourceCode == serviceItem.ResourceCode))
                            {
                                // resource is assigned to item present in current version of this service = available

                                isUsedInCurrentContract = false;
                                isUsedInOtherContract = false;
                            }
                            else if (service.PreviousServiceId.HasValue && resourcesUsedInPreviousServiceVersion.Any(res => res.ResourceCode == serviceItem.ResourceCode))
                            {
                                // resource is assigned to item present in previous version of this service = available

                                isUsedInCurrentContract = false;
                                isUsedInOtherContract = false;
                            }
                            else if (resourcesUsedInContract.Any(res => res.ResourceCode == serviceItem.ResourceCode))
                            {
                                // resource is assigned to item present in other service in this contract = unavailable

                                currentContractServicesUsed = resourcesUsedInCurrentContractVersion
                                    .Where(resource => resource.ResourceCode == serviceItem.ResourceCode && resource.ServiceId != service.ServiceId)
                                    .Select(resource => resource.ServiceDescription)
                                    .ToList();

                                isUsedInCurrentContract = currentContractServicesUsed.Count > 0;
                                isUsedInOtherContract = !isUsedInCurrentContract;
                            }
                            else if (resourcesUsedOutsideContract.Contains(serviceItem.ResourceCode))
                            {
                                // resource is assigned to item present in service in other contract = unavailable

                                isUsedInCurrentContract = false;
                                isUsedInOtherContract = true;
                            }
                            else
                            {
                                // resource is not present in any active contract = available

                                isUsedInCurrentContract = false;
                                isUsedInOtherContract = false;
                            }

                            if (isUsedInCurrentContract || isUsedInOtherContract)
                            {
                                var resourceServiceNames = new List<string>() { service.Description };
                                if (isUsedInCurrentContract)
                                {
                                    resourceServiceNames.AddRange(currentContractServicesUsed);
                                }

                                result.Add(new ReadModel.CommercialContractManagedAssignedResourceAvailabilityValidationResult
                                {
                                    ResourceCode = serviceItem.ResourceCode,
                                    ContractServiceNames = resourceServiceNames,
                                    IsUsedInCurrentContract = isUsedInCurrentContract,
                                    IsUsedInOtherContract = isUsedInOtherContract
                                });
                            }
                        }
                    }
                }
            }

            return result;
        }
        private List<ReadModel.CommercialContractEvasionManagedServicesMetadataValidationResult> ValidateMetadataManagedDefinitions(ReadModel.CommercialContractEvasion contractEvasionData, List<int> serviceIdsToEvade)
        {
            if (contractEvasionData == null)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_CONTRACTS_CONTRACTEVASION_DOES_NOT_EXIST);
            }

            var result = new List<ReadModel.CommercialContractEvasionManagedServicesMetadataValidationResult>();

            bool isValidServiceDescription;

            List<ReadModel.CommercialContractServiceMetadataDefinition> allMetadataDefinitions = readModel.GetCommercialContractServiceMetadataDefinitions();

            var contractServices = contractEvasionData.ContractServices.Where(service => serviceIdsToEvade.Contains(service.ServiceId) && service.ServiceType == ReadModel.CommercialContractServiceType.ManagedServices);
            foreach (ReadModel.CommercialContractEvasionService service in contractServices)
            {
                isValidServiceDescription = true;

                var metadataDefinitions = new List<ReadModel.CommercialContractServiceMetadataDefinition>();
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
                                    metadataDefinitions.Add(metadataDefinition);
                                }
                                else if (metadataDefinition.ServiceTypeId.Value == (int)service.ServiceType)
                                {
                                    metadataDefinitions.Add(metadataDefinition);
                                }
                            }
                            else if (metadataDefinition.CategoryId.Value == service.ServiceCategoryId)
                            {
                                metadataDefinitions.Add(metadataDefinition);
                            }
                        }
                        else if (metadataDefinition.SubCategoryId.Value == service.ServiceSubcategoryId)
                        {
                            metadataDefinitions.Add(metadataDefinition);
                        }
                    }
                    else if (metadataDefinition.ServiceArticleId.Value == service.ServiceArticleId)
                    {
                        metadataDefinitions.Add(metadataDefinition);
                    }
                }

                if (metadataDefinitions.Count > 0 && !service.IsMetadataReady)
                {
                    result.Add(new ReadModel.CommercialContractEvasionManagedServicesMetadataValidationResult
                    {
                        ContractServiceId = service.ServiceId,
                        ContractServiceName = service.Description
                    });
                    isValidServiceDescription = false;
                }

                if (!isValidServiceDescription)
                {
                    continue;
                }

                var requiredMetadataDefinitions = metadataDefinitions.Where(metadataDefinition => metadataDefinition.Required);
                List<int> requiredMetadataDefinitionsId = requiredMetadataDefinitions
                    .Select(metadataDefinition => metadataDefinition.ContractsMetadataDefinitionId)
                    .Except(service.ServiceMetadataCollection.Select(metadataDefinition => metadataDefinition.ContractServicesMetadataDefinitionId))
                    .ToList();

                if (requiredMetadataDefinitionsId.Count > 0)
                {
                    result.Add(new ReadModel.CommercialContractEvasionManagedServicesMetadataValidationResult
                    {
                        ContractServiceId = service.ServiceId,
                        ContractServiceName = service.Description
                    });
                    isValidServiceDescription = false;
                }

                if (!isValidServiceDescription)
                {
                    continue;
                }

                foreach (ReadModel.CommercialContractServiceMetadata serviceMetadata in service.ServiceMetadataCollection)
                {
                    if (requiredMetadataDefinitions.Any(definition => definition.ContractsMetadataDefinitionId == serviceMetadata.ContractServicesMetadataDefinitionId)
                        && string.IsNullOrWhiteSpace(serviceMetadata.Value))
                    {
                        result.Add(new ReadModel.CommercialContractEvasionManagedServicesMetadataValidationResult
                        {
                            ContractServiceId = service.ServiceId,
                            ContractServiceName = service.Description
                        });
                        isValidServiceDescription = false;

                        break;
                    }
                }
            }

            return result;
        }

    }
}