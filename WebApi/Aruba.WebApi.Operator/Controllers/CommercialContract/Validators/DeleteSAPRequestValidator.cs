using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Operator.Controllers.CommercialContract.Validators
{
    public class DeleteSAPRequestValidator : ApiControllerValidatorBase<DTO.CommercialContractFromSAPDeleteRequest>
    {
        public DeleteSAPRequestValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.CommercialContractFromSAPDeleteRequest request)
        {
            if (request == null)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_GENERIC_INVALIDREQUEST);
            }

            if (request.IDRichiesta < 1)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_DELETESAPREQUEST_REQUESTNOTSPECIFIED);
            }
        }
    }
}