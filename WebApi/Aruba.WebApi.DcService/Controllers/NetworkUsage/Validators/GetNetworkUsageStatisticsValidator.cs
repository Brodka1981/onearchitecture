using Aruba.Business.DTO.TECHNORAIL.NetworkUsage;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System;

namespace Aruba.WebApi.DcService.Controllers.NetworkUsage.Validators
{
    public class GetNetworkUsageStatisticsValidator : ApiControllerValidatorBase<GetNetworkUsageStatisticsParameter>
    {
        private static readonly DateTime MinDate = new DateTime(1970, 1, 1);
        public GetNetworkUsageStatisticsValidator(ApiControllerBase controller)
            : base(controller)
        {
        }

        public override void Validate(GetNetworkUsageStatisticsParameter parameter)
        {
            if (parameter.ServerId <= 0)
                throw new WorkflowOperationException(MessageCodesNetworkUsage.VLD_NETWORKUSAGE_INVALID_SERVER_ID);

            if (parameter.From < MinDate)
                throw new WorkflowOperationException(MessageCodesNetworkUsage.VLD_NETWORKUSAGE_INVALID_FROM_DATE);

            if (parameter.To < MinDate)
                throw new WorkflowOperationException(MessageCodesNetworkUsage.VLD_NETWORKUSAGE_INVALID_TO_DATE);

            if (parameter.From >= parameter.To)
                throw new WorkflowOperationException(MessageCodesNetworkUsage.VLD_NETWORKUSAGE_INVALID_FROM_TO_DATES_RANGE);
        }
    }
}