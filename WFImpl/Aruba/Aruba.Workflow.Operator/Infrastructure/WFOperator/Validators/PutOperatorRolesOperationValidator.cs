using Aruba.Interfaces.Infrastructure.Model;
using Aruba.Interfaces.Infrastructure.Model.MessageCodes;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Linq;
using DTO = Aruba.Business.Infrastructure.Model.DTO;
using RM = Aruba.Business.Infrastructure.Model.ReadModel;

namespace Aruba.Workflow.Operator.Infrastructure.WFOperator.Validators
{
    public class PutOperatorRolesOperationValidator : WorkflowOperationValidatorBase<DTO.Operator.PutOperatorRolesInternal>
    {
        public override void Validate(DTO.Operator.PutOperatorRolesInternal body)
        {
            var model = new REGISTRY_ModelInterface(UserContext);

            var user = model.GetUserById(body.UserId);
            if (user == null)
                throw new WorkflowOperationException(MessageCodesOperator.VLD_OPERATOR_USER_NOT_EXISTS);

            var roles = model.GetRoles(1, int.MaxValue).Items;
            if (roles == null)
                throw new WorkflowOperationException(MessageCodesOperator.ERR_OPERATOR_CANNOT_GET_ROLES);

            var roleIds = roles.Select(r => r.RoleID).Distinct().ToArray();
            if ((body.RoleIds != null && body.RoleIds.Any() && !body.RoleIds.All(ir => roleIds.Any(dbr => ir == dbr))))
                throw new WorkflowOperationException(MessageCodesOperator.VLD_OPERATOR_MISSING_ROLES);

        }
    }
}
