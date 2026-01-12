using DTO = Aruba.Business.Notifications.Model.DTO;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using MC = Aruba.Interfaces.Notifications.Model.MessageCodes;
using Aruba.MessageBrokerSystem.Entities;
using System;

namespace Aruba.WebApi.Notifications.Controllers.Release.Validators
{
    public class PutReleaseValidator : ApiControllerValidatorBase<DTO.PutRelease>
    {
        public PutReleaseValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.PutRelease body)
        {
            new PostReleaseValidator(Controller).Validate(body);

            if (body.ReleaseId <= 0)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_RELEASE_ID);
        }
    }
}