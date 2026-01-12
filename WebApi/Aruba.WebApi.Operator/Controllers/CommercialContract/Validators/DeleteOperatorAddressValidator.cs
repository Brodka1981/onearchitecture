using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Operator.Controllers.CommercialContract.Validators
{
    public class DeleteOperatorAddressValidator : ApiControllerValidatorBase<DTO.DeleteOperatorAddressRequest>
    {
        public DeleteOperatorAddressValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.DeleteOperatorAddressRequest request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_GENERIC_INVALIDREQUEST);
            }

            if (request.OperatorAddressId < 1)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_OPERATORADDRESSMGMT_ADDRESSNOTSPECIFIED);
            }
        }
    }
}