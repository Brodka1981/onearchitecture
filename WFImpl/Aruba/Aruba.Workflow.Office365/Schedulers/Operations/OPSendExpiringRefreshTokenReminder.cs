using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;

namespace Aruba.Workflow.Office365.Schedulers
{
    public class OPSendExpiringRefreshTokenReminder : OperationBase<SendExpiringReminderRequest, SendExpiringReminderResult, NullWorkflowOperationValidator<SendExpiringReminderRequest>>
    {
        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private readonly int _serviceTypeID = (int)ServiceType.Office365;

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPSendExpiringRefreshTokenReminder(SendExpiringReminderRequest parameter) : base(parameter)
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
        }

        public override void Run()
        {
            this.Result = new SendExpiringReminderResult();

            var message = string.Empty;
            var refreshToken = deliveryReadModelInterface.GetOffice365ValidRefreshToken();

            if (refreshToken == null || string.IsNullOrEmpty(refreshToken.Value))
            {
                message = "Refresh token missing";
            }
            else
            {
                if (refreshToken.CreatedOnUtc < DateTime.Now.AddDays(-70))
                {
                    message = $"Current refresh token is expiring";
                }
            }

            if (!string.IsNullOrEmpty(message))
            {
                base.ExecuteWorkflowAsync("Aruba.Workflow.Office365",
                    "Aruba.Workflow.Office365.Schedulers.WFSendAdminAlertOffice365Email",
                    new SendAdminAlertOffice365Email()
                    {
                        Message = $"Provisioning Office365: {message}",
                    });
            }
        }

        public override void Reverse()
        {
        }
    }
}
