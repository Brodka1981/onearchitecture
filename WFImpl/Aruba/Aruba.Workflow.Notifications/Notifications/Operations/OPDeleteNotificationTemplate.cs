using System;
using Aruba.Business.Notifications.Model.DeliveryProvider;
using Aruba.Interfaces.Notifications.Model;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Workflow.Notifications.Notifications.Operations
{
    public class OPDeleteNotificationTemplate 
        : OperationBase<DTO.DeleteNotificationTemplateInternal, 
                        RM.WFDeleteNotificationTemplateResult, 
                        NullWorkflowOperationValidator<DTO.DeleteNotificationTemplateInternal>>
    {
        public OPDeleteNotificationTemplate(DTO.DeleteNotificationTemplateInternal parameter) 
            : base(parameter)
        {
        }

        public override bool CanRetry { get { return true; } }

        public override bool CanReverse { get { return false; } }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }

        public override void Run()
        {
            var modelInterface = new NOTIFICATIONV2_ModelInterface(UserContext);

            var notification = modelInterface.GetNotification(Parameter.NotificationID);
            var languageIsoCode = modelInterface.GetLanguageIsoCode(Parameter.LanguageID);

            var updatedReleases = modelInterface.DeleteNotificationTemplate(
                Parameter.NotificationID, 
                Parameter.LanguageID, 
                Parameter.ChannelID,
                Parameter.Note,
                UserContext.UserName,
                Parameter.IsScoped);

            OperatorAreaNotificationsHelper.SendNotification(ParentWorkflow,
                OperatorAreaNotificationsTypes.DeleteNotificationTemplate,
                new
                {
                    user = UserContext.UserName,
                    sessionId = ParentWorkflow?.Message?.SessionID,
                    channel = ((DeliveryChannels)Parameter.ChannelID).ToString(),
                    channelId = Parameter.ChannelID,
                    language = languageIsoCode,
                    languageId = Parameter.LanguageID,
                    notificationType = notification.NotificationTypeCode,
                    serviceType = notification.ServiceTypeCode
                });

            OperatorAreaNotificationsHelper.SendReleaseUpdatedNotificationsIfNeeded(ParentWorkflow, UserContext.UserName, updatedReleases);

            Result = new RM.WFDeleteNotificationTemplateResult()
            {
                Success = true
            };
        }
    }
}
