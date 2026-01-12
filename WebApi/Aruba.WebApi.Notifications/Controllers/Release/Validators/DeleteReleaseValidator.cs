using DTO = Aruba.Business.Notifications.Model.DTO;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using MC = Aruba.Interfaces.Notifications.Model.MessageCodes;
using Aruba.MessageBrokerSystem.Entities;
using System;

namespace Aruba.WebApi.Notifications.Controllers.Release.Validators
{
    public class DeleteReleaseValidator : ApiControllerValidatorBase<DTO.DeleteRelease>
    {
        public DeleteReleaseValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.DeleteRelease body)
        {
            if (body == null)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_INVALID_REQUEST);

            if (body.ReleaseId <= 0)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_RELEASE_ID);
        }
    }
}