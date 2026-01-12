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
    public class MyDatacenterSendNotificationActivationValidator : WorkflowOperationValidatorBase<DTO.MyDatacenterSendActivationNotificationParameters>
    {
        public override void Validate(DTO.MyDatacenterSendActivationNotificationParameters body)
        {
            if (string.IsNullOrEmpty(body.MultiOrderID))
            {
                throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_SEND_MAIL_PAR_NOT_VALID);
            }
        }

    }
}
