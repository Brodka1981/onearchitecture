using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Operator.Controllers.CommercialContract.Validators
{
    public class PostContractServiceMetadataValidator : ApiControllerValidatorBase<DTO.CommercialContractServiceMetadataCollection>
    {
        public PostContractServiceMetadataValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.CommercialContractServiceMetadataCollection request)
        {
            if (request == null || request.ServiceMetadataCollection == null)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_METADATAINSERT_METADATAMISSING);
            }
        }
    }
}