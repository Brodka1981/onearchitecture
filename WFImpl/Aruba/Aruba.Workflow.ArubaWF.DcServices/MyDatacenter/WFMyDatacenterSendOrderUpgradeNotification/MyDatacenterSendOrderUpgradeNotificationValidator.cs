using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using NTF = Aruba.WebApi.Client.Notifications;

namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{
    public class MyDatacenterSendOrderUpgradeNotificationValidator : WorkflowOperationValidatorBase<DTO.MyDatacenterSendOrderUpgradeNotificationParameters>
    {
        public override void Validate(DTO.MyDatacenterSendOrderUpgradeNotificationParameters body)
        {
            if (body.OrderID <= 0)
            {
                throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_SEND_MAIL_PAR_NOT_VALID);
            }
        }

    }
}
