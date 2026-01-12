using Aruba.Interfaces.Infrastructure.Model.MessageCodes;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System.Linq;
using DTO = Aruba.Business.Infrastructure.Model.DTO;

namespace Aruba.WebApi.Infrastructure.Controllers.Operator.Validators
{
    public class PutOperatorRolesValidator : ApiControllerValidatorBase<DTO.Operator.PutOperatorRolesInternal>
    {

        public PutOperatorRolesValidator(ApiControllerBase controller)
            : base(controller)
        {   }

        public override void Validate(DTO.Operator.PutOperatorRolesInternal input)
        {
            if (input == null)
                throw new WorkflowOperationException(MessageCodesOperator.VLD_OPERATOR_INVALID_REQUEST);

            if (input.UserId < 0)
                throw new WorkflowOperationException(MessageCodesOperator.VLD_OPERATOR_INVALID_USER_ID);
        }
    }
}