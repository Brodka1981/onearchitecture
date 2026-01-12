using Aruba.Business.Infrastructure.Model.DTO.ServiceExpiry;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Operator.Common;

namespace Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.Validators
{
    public class OPPostChannelValidator : WorkflowOperationValidatorBase<PostChannel>
    {
        public override void Validate(PostChannel body)
        {
            if (body == null)
            {
                throw new WorkflowOperationException(MessageCodesServiceExpiry.VLD_SERVICEEXPIRY_POSTCHANNEL_DATA_REQUIRED);
            }

            if (!ServiceExpiryHelper.IsSendOnWeekDaysWellFormatted(body.SendOnWeekDays))
            {
                throw new WorkflowOperationException(MessageCodesServiceExpiry.VLD_SERVICEEXPIRY_POSTCHANNEL_WEEKDAYS_NOT_WELL_FORMATTED);
            }

            if (!ServiceExpiryHelper.IsSendBetweenHoursWellFormatted(body.SendBetweenHours))
            {
                throw new WorkflowOperationException(MessageCodesServiceExpiry.VLD_SERVICEEXPIRY_POSTCHANNEL_HOURS_NOT_WELL_FORMATTED);
            }
        }
    }
}
