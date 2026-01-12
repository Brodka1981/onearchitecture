using System;
using Aruba.Interfaces.Notifications.Model;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;
using Aruba.Interfaces.Notifications.Model.Extensions;
using Aruba.Business.Notifications.Model.DeliveryProvider;

namespace Aruba.Workflow.Notifications.Notifications.Operations
{
    public class OPPutNotificationTemplate
        : OperationBase<DTO.PutNotificationTemplateInternal, 
                        RM.WFPutNotificationTemplateInternalResult, 
                        NullWorkflowOperationValidator<DTO.PutNotificationTemplateInternal>>
    {
        public OPPutNotificationTemplate(DTO.PutNotificationTemplateInternal parameter) : base(parameter)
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
            var updatedReleases = modelInterface.PutNotificationTemplate(
                Parameter.NotificationID,
                Parameter.LanguageID,
                Parameter.ChannelID,
                Parameter.FormatID,
                Parameter.TemplateTitle,
                Parameter.TemplateContent,
                Parameter.GetTemplateParameters(),
                Parameter.GetTemplateResourcesAsPipedString(),
                Parameter.MasterTemplateID,
                Parameter.Attachments,
                Parameter.Note,
                UserContext.UserName,
                Parameter.IsScoped);

            var languageIsoCode = modelInterface.GetLanguageIsoCode(Parameter.LanguageID);
            var notification = modelInterface.GetNotification(Parameter.NotificationID);

            OperatorAreaNotificationsHelper.SendNotification(ParentWorkflow,
                OperatorAreaNotificationsTypes.PutNotificationTemplate,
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

            Result = new RM.WFPutNotificationTemplateInternalResult()
            {
                Success = true,
            };
        }
    }
}
