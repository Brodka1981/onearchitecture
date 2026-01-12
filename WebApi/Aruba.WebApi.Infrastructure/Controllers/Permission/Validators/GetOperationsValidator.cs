using Aruba.Interfaces.Infrastructure.Model.MessageCodes;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System.Linq;
using DTO = Aruba.Business.Infrastructure.Model.DTO;
using RM = Aruba.Business.Infrastructure.Model.ReadModel;

namespace Aruba.WebApi.Infrastructure.Controllers.Permission.Validators
{
    public class GetOperationsValidator : ApiControllerValidatorBase<DTO.Permission.GetOperationsRequest>
    {

        public GetOperationsValidator(ApiControllerBase controller)
            : base(controller)
        {   }

        public override void Validate(DTO.Permission.GetOperationsRequest input)
        {
            if (input == null)
                throw new WorkflowOperationException(MessageCodesPermission.VLD_PERMISSION_INVALID_REQUEST);

            if (input.PageNum < 1 || input.PageSize <= 0)
                throw new WorkflowOperationException(MessageCodesPermission.VLD_PERMISSION_INVALID_PAGING);

            if (input.OperationId.HasValue && input.OperationId < 0)
                throw new WorkflowOperationException(MessageCodesPermission.VLD_PERMISSION_INVALID_OPERATION_ID);

            if (input.PermissionId.HasValue && input.PermissionId < 0)
                throw new WorkflowOperationException(MessageCodesPermission.VLD_PERMISSION_INVALID_PERMISSION_ID);

            var properties = typeof(RM.Permission.Operation).GetProperties().Select(p => p.Name);
            if (!string.IsNullOrWhiteSpace(input.SortBy) && !properties.Select(p => p.ToUpper()).Contains(input.SortBy.ToUpper()))
                throw new WorkflowOperationException(MessageCodesPermission.VLD_PERMISSION_INVALID_SORT_FIELD.AddPar(string.Join(", ", properties)));

            var sortModes = new[] { "ASC", "DESC" };
            if (!string.IsNullOrWhiteSpace(input.SortMode) && !sortModes.Contains(input.SortMode.ToUpper()))
                throw new WorkflowOperationException(MessageCodesPermission.VLD_PERMISSION_INVALID_SORT_MODE);
        }
    }
}