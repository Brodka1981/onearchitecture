using Aruba.Interfaces.Infrastructure.Model.MessageCodes;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Infrastructure.Controllers.WebApiLog.Models;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System.Linq;
using RM = Aruba.Business.Infrastructure.Model.ReadModel.MessageBroker;

namespace Aruba.WebApi.Infrastructure.Controllers.WebApiLog.Validators
{
    public class GetWebApiExecStatsValidator : ApiControllerValidatorBase<GetWebApiExecStatsRequest>
    {
        public GetWebApiExecStatsValidator(ApiControllerBase controller)
            : base(controller)
        {
        }

        public override void Validate(GetWebApiExecStatsRequest input)
        {
            if (input == null)
                throw new WorkflowOperationException(MessageCodesWebApiLog.VLD_WEBAPILOG_INVALID_REQUEST);

            if (input.PageNum < 1 || input.PageSize <= 0)
                throw new WorkflowOperationException(MessageCodesWebApiLog.VLD_WEBAPILOG_INVALID_PAGING);

            var properties = typeof(RM.WebApiExecStat).GetProperties().Select(p => p.Name.ToUpper());
            if (!string.IsNullOrWhiteSpace(input.SortBy) && !properties.Contains(input.SortBy.ToUpper()))
                throw new WorkflowOperationException(MessageCodesWebApiLog.VLD_WEBAPILOG_INVALID_EXEC_STATS_SORT_FIELD);

            var sortModes = new[] { "ASC", "DESC" };
            if (!string.IsNullOrWhiteSpace(input.SortMode) && !sortModes.Contains(input.SortMode.ToUpper()))
                throw new WorkflowOperationException(MessageCodesWebApiLog.VLD_WEBAPILOG_INVALID_SORT_MODE);
        }
    }
}