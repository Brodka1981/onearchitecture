using System;
using Aruba.Interfaces.Notifications.Model;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;
using Aruba.Interfaces.Notifications.Model.Extensions;
using Aruba.Business.Notifications.Model.DeliveryProvider;

namespace Aruba.Workflow.Notifications.Notifications.Operations
{
    public class OPPostNotificationTemplateDraft 
        : OperationBase<DTO.PostNotificationTemplateDraftInternal, 
                        RM.WFPostNotificationTemplateDraftResult, 
                        NullWorkflowOperationValidator<DTO.PostNotificationTemplateDraftInternal>>
    {
        public OPPostNotificationTemplateDraft(DTO.PostNotificationTemplateDraftInternal parameter) : base(parameter)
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
            var notificationTemplateDraftId = 
                modelInterface.PostNotificationTemplateDraft(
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
                OperatorAreaNotificationsTypes.PostNotificationTemplateDraft,
                new
                {
                    user = UserContext.UserName,
                    sessionId = ParentWorkflow?.Message?.SessionID,
                    channel = ((DeliveryChannels)Parameter.ChannelID).ToString(),
                    draftId = notificationTemplateDraftId,
                    language = languageIsoCode,
                    notificationType = notification.NotificationTypeCode,
                    serviceType = notification.ServiceTypeCode
                });

            Result = new RM.WFPostNotificationTemplateDraftResult()
            {
                Success = true,
            };
        }
    }
}
