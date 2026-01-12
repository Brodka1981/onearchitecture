using Aruba.Interfaces.Infrastructure.Model;
using Aruba.Interfaces.Infrastructure.Model.MessageCodes;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.Infrastructure.Model.DTO;
using RM = Aruba.Business.Infrastructure.Model.ReadModel;

namespace Aruba.Workflow.Operator.Infrastructure.WFOperator.Validators
{
    public class PutOperatorStatusOperationValidator : WorkflowOperationValidatorBase<DTO.Operator.PutOperatorStatusInternal>
    {
        public override void Validate(DTO.Operator.PutOperatorStatusInternal body)
        {
            var model = new REGISTRY_ModelInterface(UserContext);

            var user = model.GetUserById(body.UserId);
            if (user == null)
                throw new WorkflowOperationException(MessageCodesOperator.VLD_OPERATOR_USER_NOT_EXISTS);

            var currentStatus = (RM.Operator.OperatorStatuses)user.StatusId;
            if (currentStatus == RM.Operator.OperatorStatuses.Deleted)
                throw new WorkflowOperationException(MessageCodesOperator.VLD_OPERATOR_USER_STATUS_NOT_ALLOWED.AddPar(currentStatus.ToString()));
        }
    }
}
