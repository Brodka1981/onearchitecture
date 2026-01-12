using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System.Linq;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Operator.Controllers.CommercialContract.Validators
{
    public class PostContractMigrationValidator : ApiControllerValidatorBase<DTO.InsertCommercialContractMigrationRequest>
    {
        public PostContractMigrationValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.InsertCommercialContractMigrationRequest request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_GENERIC_INVALIDREQUEST);
            }

            if (request.ContractId < 1)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMON_CONTRACTNOTSPECIFIED);
            }

            if (request.NewLoginId < 1)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTMIGRATION_LOGINNOTSPECIFIED);
            }

            if (request.ContractCodeMappings == null || !request.ContractCodeMappings.Any() || request.ContractCodeMappings.Any(mapping => string.IsNullOrWhiteSpace(mapping.CurrentContractCode)))
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTMIGRATION_CODEMAPPINGSNOTSPECIFIED);
            }
            if (request.MigrationDate == null)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_CONTRACTMIGRATION_MIGRATIONDATENOTSET);
            }
        }
                
    }
}