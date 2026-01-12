using DTO = Aruba.Business.Notifications.Model.DTO;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using MC = Aruba.Interfaces.Notifications.Model.MessageCodes;
using Aruba.MessageBrokerSystem.Entities;
using System;

namespace Aruba.WebApi.Notifications.Controllers.Release.Validators
{
    public class PostReleaseValidator : ApiControllerValidatorBase<DTO.PostRelease>
    {
        public PostReleaseValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.PostRelease body)
        {
            if (body == null)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_INVALID_REQUEST);

            if (string.IsNullOrWhiteSpace(body.ReleaseName) || body.ReleaseName.Length > 100)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_RELEASE_NAME);

            if (body.StatusId.HasValue && body.StatusId.Value > 2)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_INVALID_RELEASE_STATUS);
        }
    }
}