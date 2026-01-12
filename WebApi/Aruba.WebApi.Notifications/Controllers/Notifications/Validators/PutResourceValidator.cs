using DTO = Aruba.Business.Notifications.Model.DTO;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using MC = Aruba.Interfaces.Notifications.Model.MessageCodes;
using Aruba.MessageBrokerSystem.Entities;
using System;

namespace Aruba.WebApi.Notifications.Controllers.Notifications.Validators
{
    public class PutResourceValidator : ApiControllerValidatorBase<DTO.PutResource>
    {
        public PutResourceValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.PutResource body)
        {
            new PostResourceValidator(Controller).Validate(body);

            if (body.ResourceID <= 0)
                throw new WorkflowOperationException(MC.MessageCodes.VLD_NOTIFICATION_BAD_RESOURCE_ID);
        }
    }
}