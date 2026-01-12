using Aruba.Interfaces.Infrastructure.Model;
using Aruba.Interfaces.Infrastructure.Model.MessageCodes;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System;
using DTO = Aruba.Business.Infrastructure.Model.DTO;
using RM = Aruba.Business.Infrastructure.Model.ReadModel;

namespace Aruba.WebApi.Infrastructure.Controllers.Operator.Validators
{
    public class PutOperatorStatusValidator : ApiControllerValidatorBase<DTO.Operator.PutOperatorStatusInternal>
    {
        REGISTRY_ReadModelInterface _readModel;

        public PutOperatorStatusValidator(ApiControllerBase controller)
            : base(controller)
        {
            _readModel = new REGISTRY_ReadModelInterface(controller.UserContext);
        }

        public override void Validate(DTO.Operator.PutOperatorStatusInternal input)
        {
            if (input == null)
                throw new WorkflowOperationException(MessageCodesOperator.VLD_OPERATOR_INVALID_REQUEST);

            if (input.UserId < 0)
                throw new WorkflowOperationException(MessageCodesOperator.VLD_OPERATOR_INVALID_USER_ID);

            if (!Enum.IsDefined(typeof(RM.Operator.OperatorStatuses), input.StatusId))
                throw new WorkflowOperationException(MessageCodesOperator.VLD_OPERATOR_UNKNOWN_STATUS);

            switch((DTO.Operator.OperatorStatuses) input.StatusId)
            {
                case DTO.Operator.OperatorStatuses.Creating:
                case DTO.Operator.OperatorStatuses.Active:
                case DTO.Operator.OperatorStatuses.Inactive:
                case DTO.Operator.OperatorStatuses.Activating:
                case DTO.Operator.OperatorStatuses.Importing:
                case DTO.Operator.OperatorStatuses.Deleted:
                    break;
                default:
                    throw new WorkflowOperationException(MessageCodesOperator.VLD_OPERATOR_UNKNOWN_STATUS);
            }
        }
    }
}