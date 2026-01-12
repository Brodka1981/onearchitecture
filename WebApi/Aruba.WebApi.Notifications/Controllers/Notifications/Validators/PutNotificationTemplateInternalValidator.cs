using System.Linq;
using DTO = Aruba.Business.Notifications.Model.DTO;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using MC = Aruba.Interfaces.Notifications.Model.MessageCodes;
using Aruba.MessageBrokerSystem.Entities;
using System;
using Aruba.Interfaces.Notifications.Model.Extensions;

namespace Aruba.WebApi.Notifications.Controllers.Notifications.Validators
{
    public class PutNotificationTemplateInternalValidator : ApiControllerValidatorBase<DTO.PutNotificationTemplateInternal>
    {
        public PutNotificationTemplateInternalValidator(ApiControllerBase controller) : base(controller)
        {
        }

        public override void Validate(DTO.PutNotificationTemplateInternal body)
        {
            new PostNotificationTemplateInternalValidator(Controller).Validate(body);
        }
    }
}