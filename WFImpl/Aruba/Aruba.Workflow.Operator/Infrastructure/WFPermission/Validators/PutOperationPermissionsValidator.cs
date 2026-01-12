using Aruba.Interfaces.Infrastructure.Model;
using Aruba.Interfaces.Infrastructure.Model.MessageCodes;
using Aruba.MessageBrokerSystem.Entities;
using System.Linq;
using DTO = Aruba.Business.Infrastructure.Model.DTO;

namespace Aruba.Workflow.Operator.Infrastructure.WFPermission.Validators
{
    public class PutOperationPermissionsValidator : WorkflowOperationValidatorBase<DTO.Permission.PutOperationPermissionsInternal>
    {
        public override void Validate(DTO.Permission.PutOperationPermissionsInternal body)
        {
            var model = new REGISTRY_ModelInterface(UserContext);

            var permissions = model.GetPermissions(1, int.MaxValue).Items;
            if (permissions == null)
                throw new WorkflowOperationException(MessageCodesOperator.ERR_OPERATOR_CANNOT_GET_PERMISSIONS);

            var permissionIds = permissions.Select(r => r.PermissionID).Distinct().ToArray();
            if ((body.PermissionIds != null && body.PermissionIds.Any() && !body.PermissionIds.All(ip => permissionIds.Any(dbp => ip == dbp))))
                throw new WorkflowOperationException(MessageCodesOperator.VLD_OPERATOR_MISSING_PERMISSION);

        }
    }
}
