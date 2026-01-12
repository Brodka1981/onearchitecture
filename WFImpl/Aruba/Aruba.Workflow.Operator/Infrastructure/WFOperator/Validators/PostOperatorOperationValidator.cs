using Aruba.Business.Infrastructure.Model.DTO.Operator;
using Aruba.Interfaces.Infrastructure.Model;
using Aruba.Interfaces.Infrastructure.Model.MessageCodes;
using Aruba.MessageBrokerSystem.Entities;
using System.Linq;
using DTO = Aruba.Business.Infrastructure.Model.DTO;

namespace Aruba.Workflow.Operator.Infrastructure.WFOperator.Validators
{
    public class PostOperatorOperationValidator : WorkflowOperationValidatorBase<DTO.Operator.PostOperatorInternal>
    {
        public override void Validate(DTO.Operator.PostOperatorInternal body)
        {
            var registryModel = new REGISTRY_ModelInterface(UserContext);
            var commSysModel = new COMMSYS_ModelInterface(UserContext);

            var user = registryModel.GetUserByUsername(body.Username);
            if (user != null && user.StatusId != (int)OperatorStatuses.Deleted)
                    throw new WorkflowOperationException(MessageCodesOperator.VLD_OPERATOR_USER_ALREADY_EXISTS);

            var allowedSubjects = commSysModel.GetOperatorSubjects();
            if(allowedSubjects == null)
                throw new WorkflowOperationException(MessageCodesOperator.ERR_OPERATOR_CANNOT_GET_OPERATOR_SUBJECTS);

            var allowedSubjectIds = allowedSubjects.Select(s => s.SubjectId).Distinct().ToArray();
            if (!allowedSubjectIds.Contains(body.SubjectId))
                throw new WorkflowOperationException(MessageCodesOperator.VLD_OPERATOR_SUBJECT_NOT_ALLOWED
                    .AddPar(body.SubjectId, string.Join(", ", allowedSubjects.Select(s => s.SubjectCode))));

            var roles = registryModel.GetRoles(1, int.MaxValue).Items;
            if (roles == null)
                throw new WorkflowOperationException(MessageCodesOperator.ERR_OPERATOR_CANNOT_GET_ROLES);

            var roleIds = roles.Select(r => r.RoleID).Distinct().ToArray();
            if (body.RoleIds != null && body.RoleIds.Any() && !body.RoleIds.All(ir => roleIds.Any(dbr => ir == dbr)))
                throw new WorkflowOperationException(MessageCodesOperator.VLD_OPERATOR_MISSING_ROLES);
        }
    }
}
