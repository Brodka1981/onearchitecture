using Aruba.Interfaces.Infrastructure.Model.MessageCodes;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.Infrastructure.Model.DTO.MessageBroker;

namespace Aruba.WebApi.Infrastructure.Controllers.MessageBroker.Validators
{
    public class PutConfigQueueValidator : ApiControllerValidatorBase<DTO.PutConfigQueue>
    {
        public PutConfigQueueValidator(ApiControllerBase controller)
            : base(controller)
        {
        }

        public override void Validate(DTO.PutConfigQueue input)
        {
            if (input == null)
                throw new WorkflowOperationException(MessageCodesMessageBroker.VLD_MSGBROKER_INVALID_REQUEST);

            if (string.IsNullOrWhiteSpace(input.Name))
                throw new WorkflowOperationException(MessageCodesMessageBroker.VLD_MSGBROKER_INVALID_QUEUE_NAME);

            if (input.ConsumerInstances < 0)
                throw new WorkflowOperationException(MessageCodesMessageBroker.VLD_MSGBROKER_INVALID_CONSUMER_INSTANCES);
        }
    }
}