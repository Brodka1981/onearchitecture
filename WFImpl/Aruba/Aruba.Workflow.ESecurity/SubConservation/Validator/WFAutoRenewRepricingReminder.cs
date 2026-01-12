using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.Generic;

namespace Aruba.Workflow.ESecurity.SubConservation.Validator
{
    public class WFAutoRenewRepricingReminder : WorkflowOperationValidatorBase<AutoRenewRepricingReminderSetup>
    {
        public override void Validate(AutoRenewRepricingReminderSetup body)
        {
            string className = $"{nameof(WFAutoRenewRepricingReminder)}";
            string requestName = $"{nameof(WFAutoRenewRepricingReminder)}";
            if (body == null)
                throw new WorkflowOperationException(
                    MessageCodesESecurity.ERR_WF_MISS_PARAM.AddPar(new List<string>
                    {
                          className,
                          requestName
                    }.ToArray())
                    );

            if (body.DayReminder <= 0)
                throw new WorkflowOperationException(
                   MessageCodesESecurity.ERR_OP_MISS_PARAM.AddPar(new List<string>
                   {
                          className,
                          $"{nameof(body.DayReminder)}"
                   }.ToArray())
                   );
        }
    }
}
