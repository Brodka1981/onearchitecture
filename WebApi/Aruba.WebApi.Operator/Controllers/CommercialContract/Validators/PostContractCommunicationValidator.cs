using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.DTO;

namespace Aruba.WebApi.Operator.Controllers.Validators
{
    public class PostContractCommunicationValidator : ApiControllerValidatorBase<DTO.CommercialContractCommunication>
    {
        public PostContractCommunicationValidator(ApiControllerBase controller) : base(controller) { }

        public override void Validate(DTO.CommercialContractCommunication entity)
        {
            if (entity == null)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_GENERIC_INVALIDREQUEST);
            }
        }
    }
}