using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.WFNotification
{
    public class ReadNotificationDetailsValidator : WorkflowOperationValidatorBase<DTO.ReadNotificationDetails>
    {
        public override void Validate(DTO.ReadNotificationDetails body)
        {
            if (body.NotificationEventID <= 0)
                throw new WorkflowOperationException(MessageCodesNotification.VLD_NOTIFICATION_NOTIFICATIONEVENTID_GT_ZERO);
        }
    }
}
