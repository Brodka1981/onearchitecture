using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;

namespace Aruba.Workflow.Office365.Schedulers
{
    public class OPSendAdminAlertOffice365Email : OperationBase<SendAdminAlertOffice365Email, PostNotificationEventResult, NullWorkflowOperationValidator<SendAdminAlertOffice365Email>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPSendAdminAlertOffice365Email(SendAdminAlertOffice365Email parameter) : base(parameter)
        {

        }

        public override void Run()
        {
            //Built deliveryData
            var deliveryData = new List<PostDeliveryData>();
            deliveryData.Add(new PostDeliveryData
            {
                ChannelID = 1,
                Recipient = ConfigurationManager.AppSettings["mail.address.admin"],
                ID = Guid.NewGuid()
            });

            //Add copy address if exists
            string mailCopyAddress = ConfigurationManager.AppSettings["mail.address.from"];
            if (!string.IsNullOrEmpty(mailCopyAddress))
            {
                deliveryData.Add(new PostDeliveryData
                {
                    ChannelID = 1,
                    Recipient = mailCopyAddress,
                    ID = Guid.NewGuid(),
                    IsCopy = true,
                    SubjectCopyPrefix = "(copia) "
                });
            }

            var notificationEvent = new PostNotificationEvent();
            notificationEvent.DeliveryData = deliveryData;
            notificationEvent.CompanyCode = UserContext.CompanyCode;
            notificationEvent.BrandCode = UserContext.CompanyCode;
            notificationEvent.NotificationTypeID = (int)NotificationType.Office365_Admin_Alert;
            notificationEvent.LanguageID = 1;
            notificationEvent.Username = UserContext.UserName;
            notificationEvent.NotificationEventParameters = new List<PostNotificationEventParameter>()
            {
                new PostNotificationEventParameter() {Name = "MESSAGE", Value = Parameter.Message },
            };

            var wf = ExecuteWorkflowAsync("Aruba.Workflow.ArubaWF", "Aruba.Workflow.ArubaWF.WFNotification.WFSendNotificationEvent", notificationEvent);
            if (wf != null)
                Result = wf.GetResultValue<PostNotificationEventResult>();

        }

        public override void Reverse()
        {

        }
    }
}
