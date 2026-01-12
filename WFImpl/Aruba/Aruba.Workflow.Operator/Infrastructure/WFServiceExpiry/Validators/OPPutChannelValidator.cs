using Aruba.Business.Infrastructure.Model.DTO.ServiceExpiry;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Operator.Common;

namespace Aruba.Workflow.Operator.Infrastructure.WFServiceExpiry.Validators
{
    public class OPPutChannelValidator : WorkflowOperationValidatorBase<PutChannel>
    {
        public override void Validate(PutChannel body)
        {
            if (body == null)
            {
                throw new WorkflowOperationException(MessageCodesServiceExpiry.VLD_SERVICEEXPIRY_PUTCHANNEL_DATA_REQUIRED);
            }

            if (!ServiceExpiryHelper.IsSendOnWeekDaysWellFormatted(body.SendOnWeekDays))
            {
                throw new WorkflowOperationException(MessageCodesServiceExpiry.VLD_SERVICEEXPIRY_PUTCHANNEL_WEEKDAYS_NOT_WELL_FORMATTED);
            }

            if (!ServiceExpiryHelper.IsSendBetweenHoursWellFormatted(body.SendBetweenHours))
            {
                throw new WorkflowOperationException(MessageCodesServiceExpiry.VLD_SERVICEEXPIRY_PUTCHANNEL_HOURS_NOT_WELL_FORMATTED);
            }
        }
    }
}
