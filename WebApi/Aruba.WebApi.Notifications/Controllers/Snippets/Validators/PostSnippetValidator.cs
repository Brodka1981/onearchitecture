using Aruba.Interfaces.Notifications.Model.Extensions;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using DTO = Aruba.Business.Notifications.Model.DTO;
using MC = Aruba.Interfaces.Notifications.Model.MessageCodes;

namespace Aruba.WebApi.Notifications.Controllers.Snippets.Validators
{
    public sealed class PostSnippetValidator : ApiControllerValidatorBase<DTO.PostSnippet>
    {
        public PostSnippetValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.PostSnippet body)
        {
            if (body == null)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_INVALID_REQUEST);

            if (string.IsNullOrWhiteSpace(body.SnippetName) || 
                    body.SnippetName.Length > 50 || 
                    !SnippetsParser.IsValidSnippetName(body.SnippetName))
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_SNIPPET_BAD_NAME);

            if (string.IsNullOrWhiteSpace(body.Description) || body.Description.Length > 255)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_SNIPPET_BAD_DESCRIPTION);
            
            if (string.IsNullOrWhiteSpace(body.Snippet))
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_SNIPPET_BAD_TEXT);

            if (ResourceParser.TextContainsResources(body.Snippet) || 
                    ParametersParser.TextContainsParameters(body.Snippet) ||
                    SnippetsParser.TextContainsSnippets(body.Snippet))
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_SNIPPET_BAD_TEXT);
        }
    }
}