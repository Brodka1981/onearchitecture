using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.WebApi.Controllers.Notifications
{
    public class NotificationsValidator : ApiControllerValidatorBase<DTO.ReadNotificationDetails>
    {
        public NotificationsValidator(ApiControllerBase controller)
            : base(controller)
        { }

        public override void Validate(DTO.ReadNotificationDetails body)
        {
            if (body.NotificationEventID <= 0)
                throw new WorkflowOperationException(MessageCodesNotification.VLD_NOTIFICATION_NOTIFICATIONEVENTID_GT_ZERO);
        }
    }
}