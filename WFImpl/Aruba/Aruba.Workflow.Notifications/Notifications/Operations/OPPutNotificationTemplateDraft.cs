using System;
using Aruba.Interfaces.Notifications.Model;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;
using Aruba.Interfaces.Notifications.Model.Extensions;
using Aruba.Business.Notifications.Model.DeliveryProvider;

namespace Aruba.Workflow.Notifications.Notifications.Operations
{
    public class OPPutNotificationTemplateDraft
        : OperationBase<DTO.PutNotificationTemplateDraftInternal, 
                        RM.WFPutNotificationTemplateDraftResult, 
                        NullWorkflowOperationValidator<DTO.PutNotificationTemplateDraftInternal>>
    {
        public OPPutNotificationTemplateDraft(DTO.PutNotificationTemplateDraftInternal parameter) : base(parameter)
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
            modelInterface.PutNotificationTemplateDraft(
                Parameter.NotificationTemplateDraftID,         
                Parameter.NotificationID,
                Parameter.LanguageID,
                Parameter.ChannelID,
                Parameter.FormatID,
                Parameter.TemplateTitle,
                Parameter.TemplateContent,
                Parameter.StatusID,
                Parameter.GetTemplateParameters(),
                Parameter.GetTemplateResourcesAsPipedString(),
                Parameter.MasterTemplateID,
                Parameter.Attachments,
                Parameter.Note,
                UserContext.UserName,
                Parameter.IsScoped);

            var notification = modelInterface.GetNotification(Parameter.NotificationID);            
            var languageIsoCode = modelInterface.GetLanguageIsoCode(Parameter.LanguageID);

            OperatorAreaNotificationsHelper.SendNotification(ParentWorkflow,
                OperatorAreaNotificationsTypes.PutNotificationTemplateDraft,
                new
                {
                    user = UserContext.UserName,
                    sessionId = ParentWorkflow?.Message?.SessionID,
                    channel = ((DeliveryChannels)Parameter.ChannelID).ToString(),
                    draftId = Parameter.NotificationTemplateDraftID,
                    language = languageIsoCode,
                    notificationType = notification.NotificationTypeCode,
                    serviceType = notification.ServiceTypeCode
                });

            Result = new RM.WFPutNotificationTemplateDraftResult()
            {
                Success = true,
            };
        }
    }
}
