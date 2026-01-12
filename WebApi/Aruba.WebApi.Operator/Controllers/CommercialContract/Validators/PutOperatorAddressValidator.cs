using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Operator.Controllers.CommercialContract.Validators
{
    public class PutOperatorAddressValidator : ApiControllerValidatorBase<DTO.CommercialContractOperatorAddressInfo>
    {
        public PutOperatorAddressValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.CommercialContractOperatorAddressInfo entity)
        {
            if (entity == null)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_GENERIC_INVALIDREQUEST);
            }

            if (!entity.OperatorAddressId.HasValue || entity.OperatorAddressId < 1)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_OPERATORADDRESSMGMT_ADDRESSNOTSPECIFIED);
            }

            if (string.IsNullOrWhiteSpace(entity.Email))
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_OPERATORADDRESSMGMT_EMAILNOTSPECIFIED);
            }

            if (!Utils.ValidationHelper.IsValidEmailAddress(entity.Email))
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_OPERATORADDRESSMGMT_EMAILNOTVALID);
            }
        }
    }
}