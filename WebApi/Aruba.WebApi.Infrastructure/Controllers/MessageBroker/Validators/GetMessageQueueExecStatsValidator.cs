using Aruba.Interfaces.Infrastructure.Model.MessageCodes;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.WebApi.Infrastructure.Controllers.MessageBroker.Models;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System.Linq;
using RM = Aruba.Business.Infrastructure.Model.ReadModel.MessageBroker;

namespace Aruba.WebApi.Infrastructure.Controllers.MessageBroker.Validators
{
    public class GetMessageQueueExecStatsValidator : ApiControllerValidatorBase<GetMessageQueueExecStatsRequest>
    {
        public GetMessageQueueExecStatsValidator(ApiControllerBase controller)
            : base(controller)
        {
        }

        public override void Validate(GetMessageQueueExecStatsRequest input)
        {
            if (input == null)
                throw new WorkflowOperationException(MessageCodesMessageBroker.VLD_MSGBROKER_INVALID_REQUEST);

            if (input.PageNum < 1 || input.PageSize <= 0)
                throw new WorkflowOperationException(MessageCodesMessageBroker.VLD_MSGBROKER_INVALID_PAGING);

            var properties = typeof(RM.MessageQueueExecStat).GetProperties().Select(p => p.Name.ToUpper());
            if (!string.IsNullOrWhiteSpace(input.SortBy) && !properties.Contains(input.SortBy.ToUpper()))
                throw new WorkflowOperationException(MessageCodesMessageBroker.VLD_MSGBROKER_INVALID_MESSAGEQUEUE_EXECSTATS_SORT_FIELD);

            var sortModes = new[] { "ASC", "DESC" };
            if (!string.IsNullOrWhiteSpace(input.SortMode) && !sortModes.Contains(input.SortMode.ToUpper()))
                throw new WorkflowOperationException(MessageCodesMessageBroker.VLD_MSGBROKER_INVALID_SORT_MODE);
        }
    }
}