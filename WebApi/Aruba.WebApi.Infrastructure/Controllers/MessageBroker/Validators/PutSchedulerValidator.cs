using Aruba.Business.Infrastructure.Model.Common;
using Aruba.Interfaces.Infrastructure.Model.MessageCodes;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System;
using System.Linq;
using DTO = Aruba.Business.Infrastructure.Model.DTO.MessageBroker;

namespace Aruba.WebApi.Infrastructure.Controllers.MessageBroker.Validators
{
    public class PutSchedulerValidator : ApiControllerValidatorBase<DTO.PutScheduler>
    {
        public PutSchedulerValidator(ApiControllerBase controller)
            : base(controller)
        {
        }

        public override void Validate(DTO.PutScheduler body)
        {
            if (body == null)
                throw new WorkflowOperationException(MessageCodesMessageBroker.VLD_MSGBROKER_INVALID_REQUEST);

            if (body.SchedulerID < 0)
                throw new WorkflowOperationException(MessageCodesMessageBroker.VLD_MSGBROKER_SCHEDULER_ID_NOT_SPECIFIED);

            if (body.ConsoleID != null && body.ConsoleID <= 0)
                throw new WorkflowOperationException(MessageCodesMessageBroker.VLD_MSGBROKER_INVALID_CONSOLE_ID);

            if (body.NextQuantity != null && body.NextQuantity < 0)
                throw new WorkflowOperationException(MessageCodesMessageBroker.VLD_MSGBROKER_INVALID_NEXT_QUANTITY);

            if (!Enum.IsDefined(typeof(SchedulerUmTypes), body.UM))
                throw new WorkflowOperationException(MessageCodesMessageBroker.VLD_MSGBROKER_INVALID_UM);
        }
    }
}