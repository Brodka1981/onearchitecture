using System.Collections.Generic;
using System.Linq;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator.CommercialContract.EvadeContract
{
    public class InsertContractServiceMetadataValidator : WorkflowOperationValidatorBase<DTO.CommercialContractServiceMetadataCollection>
    {
        public override void Validate(DTO.CommercialContractServiceMetadataCollection data)
        {
            TECHNO_COMM_ReadModelInterface readModel = new TECHNO_COMM_ReadModelInterface(UserContext);
            ReadModel.CommercialContractEvasion contract = readModel.GetCommercialContractEvasion(data.ContractId, data.ContractVersionId);

            IEnumerable<int> requestServiceIds = data.ServiceMetadataCollection.Select(service => service.ServiceId);
            IEnumerable<ReadModel.CommercialContractEvasionService> servicesToCheck = contract.ContractServices.Where(service => requestServiceIds.Contains(service.ServiceId));

            /*if (servicesToCheck.Any(service => !service.CanEvade))
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_METADATAINSERT_ASSIGNMENTNOTALLOWED);
            }*/

            if (requestServiceIds.Any(requestServiceId => !contract.ContractServices.Any(service => service.ServiceId == requestServiceId)))
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_METADATAINSERT_INVALIDSERVICE);
            }

            List<ReadModel.CommercialContractServiceMetadataDefinition> allMetadataDefinitions = readModel.GetCommercialContractServiceMetadataDefinitions();

            foreach (ReadModel.CommercialContractEvasionService service in servicesToCheck)
            {
                List<ReadModel.CommercialContractServiceMetadataDefinition> serviceMetadataDefinitions = GetMetadataDefinitionsForService(service, allMetadataDefinitions);

                List<DTO.CommercialContractServiceMetadataItem> requestServiceMetadataItems = data.ServiceMetadataCollection.Single(serviceMetadata => serviceMetadata.ServiceId == service.ServiceId).MetadataItems ?? new List<DTO.CommercialContractServiceMetadataItem>();
                IEnumerable<ReadModel.CommercialContractServiceMetadataDefinition> requiredMetadataDefinitions = serviceMetadataDefinitions.Where(metadataDefinition => metadataDefinition.Required);
                IEnumerable<int> requiredMetadataDefinitionsId = requiredMetadataDefinitions
                    .Select(metadataDefinition => metadataDefinition.ContractsMetadataDefinitionId)
                    .Except(requestServiceMetadataItems.Select(metadataDefinition => metadataDefinition.ContractServicesMetadataDefinitionId));

                if (requiredMetadataDefinitionsId.Any())
                {
                    throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_METADATAINSERT_REQUIREDVALUEMISSING);
                }

                foreach (DTO.CommercialContractServiceMetadataItem requestServiceMetadataItem in requestServiceMetadataItems)
                {
                    ReadModel.CommercialContractServiceMetadataDefinition serviceMetadataDefinition = serviceMetadataDefinitions
                        .SingleOrDefault(metadataDefinition => metadataDefinition.ContractsMetadataDefinitionId == requestServiceMetadataItem.ContractServicesMetadataDefinitionId);

                    if (serviceMetadataDefinition == null || serviceMetadataDefinition.Key != requestServiceMetadataItem.Key)
                    {
                        throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_METADATAINSERT_INVALIDKEY.AddPar(requestServiceMetadataItem.Key));
                    }

                    string trimmedValue = null;
                    if (requestServiceMetadataItem.Value != null)
                    {
                        trimmedValue = requestServiceMetadataItem.Value.Trim(new[] { '\t', '\n', '\r', ' ' });
                    }

                    if (requiredMetadataDefinitions.Any(definition => definition.ContractsMetadataDefinitionId == requestServiceMetadataItem.ContractServicesMetadataDefinitionId)
                        && string.IsNullOrEmpty(trimmedValue))
                    {
                        throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_METADATAINSERT_REQUIREDVALUEEMPTY.AddPar(serviceMetadataDefinition.Key));
                    }

                    if (serviceMetadataDefinition.Values != null && !serviceMetadataDefinition.Values.Any(value => value.Value == trimmedValue))
                    {
                        throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_METADATAINSERT_INVALIDVALUE.AddPar(serviceMetadataDefinition.Key));
                    }
                }
            }
        }

        private List<ReadModel.CommercialContractServiceMetadataDefinition> GetMetadataDefinitionsForService(ReadModel.CommercialContractEvasionService service, List<ReadModel.CommercialContractServiceMetadataDefinition> allMetadataDefinitions)
        {
            List<ReadModel.CommercialContractServiceMetadataDefinition> serviceMetadataDefinitions = new List<ReadModel.CommercialContractServiceMetadataDefinition>();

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
                        else if (metadataDefinition.CategoryId.Value == service.ServiceCategoryId)
                        {
                            serviceMetadataDefinitions.Add(metadataDefinition);
                        }
                    }
                    else if (metadataDefinition.SubCategoryId.Value == service.ServiceSubcategoryId)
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
    }
}