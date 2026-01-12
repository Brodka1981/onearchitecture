using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.Notifications.Model.DTO;
using MC = Aruba.Interfaces.Notifications.Model.MessageCodes;

namespace Aruba.WebApi.Notifications.Controllers.Snippets.Validators
{
    public sealed class PutSnippetValidator : ApiControllerValidatorBase<DTO.PutSnippet>
    {
        public PutSnippetValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.PutSnippet body)
        {
            if (body.SnippetID <= 0)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_SNIPPET_ID);

            new PostSnippetValidator(Controller).Validate(body);
        }
    }
}