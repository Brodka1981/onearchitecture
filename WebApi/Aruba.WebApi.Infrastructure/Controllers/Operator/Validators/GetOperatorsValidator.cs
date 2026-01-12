using Aruba.Interfaces.Infrastructure.Model.MessageCodes;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System.Linq;
using DTO = Aruba.Business.Infrastructure.Model.DTO;
using RM = Aruba.Business.Infrastructure.Model.ReadModel;

namespace Aruba.WebApi.Infrastructure.Controllers.Operator.Validators
{
    public class GetOperatorsValidator : ApiControllerValidatorBase<DTO.Operator.GetOperatorsRequest>
    {

        public GetOperatorsValidator(ApiControllerBase controller)
            : base(controller)
        {   }

        public override void Validate(DTO.Operator.GetOperatorsRequest input)
        {
            if (input == null)
                throw new WorkflowOperationException(MessageCodesOperator.VLD_OPERATOR_INVALID_REQUEST);

            if (input.PageNum < 1 || input.PageSize <= 0)
                throw new WorkflowOperationException(MessageCodesOperator.VLD_OPERATOR_INVALID_PAGING);

            if (input.UserId.HasValue && input.UserId < 0)
                throw new WorkflowOperationException(MessageCodesOperator.VLD_OPERATOR_INVALID_USER_ID);

            var properties = typeof(RM.Operator.Operator).GetProperties().Where(p => p.Name != "Roles").Select(p => p.Name.ToUpper());
            if (!string.IsNullOrWhiteSpace(input.SortBy) && !properties.Contains(input.SortBy.ToUpper()))
                throw new WorkflowOperationException(MessageCodesOperator.VLD_OPERATOR_INVALID_SORT_FIELD);

            var sortModes = new[] { "ASC", "DESC" };
            if (!string.IsNullOrWhiteSpace(input.SortMode) && !sortModes.Contains(input.SortMode.ToUpper()))
                throw new WorkflowOperationException(MessageCodesOperator.VLD_OPERATOR_INVALID_SORT_MODE);
        }
    }
}