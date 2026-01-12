using Aruba.Interfaces.Infrastructure.Model;
using Aruba.Interfaces.Infrastructure.Model.MessageCodes;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Utils;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System.Linq;
using DTO = Aruba.Business.Infrastructure.Model.DTO;

namespace Aruba.WebApi.Infrastructure.Controllers.Operator.Validators
{
    public class PostOperatorValidator : ApiControllerValidatorBase<DTO.Operator.PostOperatorInternal>
    {
        COMMSYS_ReadModelInterface _readModel;

        public PostOperatorValidator(ApiControllerBase controller)
            : base(controller)
        {
            _readModel = new COMMSYS_ReadModelInterface(controller.UserContext);
        }

        public override void Validate(DTO.Operator.PostOperatorInternal input)
        {
            if (input == null)
                throw new WorkflowOperationException(MessageCodesOperator.VLD_OPERATOR_INVALID_REQUEST);

            if (string.IsNullOrWhiteSpace(input.Username))
                throw new WorkflowOperationException(MessageCodesOperator.VLD_OPERATOR_USERNAME_NOT_SPECIFIED);

            if (input.CryptedPassword == null || string.IsNullOrWhiteSpace(input.CryptedPassword.ToString()))
                throw new WorkflowOperationException(MessageCodesOperator.VLD_OPERATOR_PASSWORD_NOT_SPECIFIED);

            if (!ValidationHelper.IsValidCerberoPassword(input.CryptedPassword.GetClearTextValue()))
                throw new WorkflowOperationException(MessageCodesOperator.VLD_OPERATOR_INVALID_PASSWORD);

            if (input.SubjectId < 0)
                throw new WorkflowOperationException(MessageCodesOperator.VLD_OPERATOR_SUBJECT_ID_NOT_SPECIFIED);
        }
    }
}