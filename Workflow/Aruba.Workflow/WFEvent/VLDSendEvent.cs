using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.WFEvent
{
    public class VLDSendEvent : WorkflowOperationValidatorBase<EventBase>
    {
        public override void Validate(EventBase body)
        {
            if (body == null)
            {
                throw new WorkflowOperationException(MessageCodesSystem.ERR_SYS_SENDEVENT, "Parameter is null");
            }

            if (body.EventData == null)
            {
                throw new WorkflowOperationException(MessageCodesSystem.ERR_SYS_SENDEVENT, "Parameter EventData is null");
            }
        }
    }
}
