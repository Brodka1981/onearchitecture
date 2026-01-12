using System;
using Aruba.Business.Notifications.Model.DeliveryProvider;
using Aruba.Interfaces.Notifications.Model;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Workflow.Notifications.Notifications.Operations
{
    public class OPDeleteNotificationTemplateDraft
        : OperationBase<DTO.DeleteNotificationTemplateDraftInternal, 
                        RM.WFDeleteNotificationTemplateDraftResult, 
                        NullWorkflowOperationValidator<DTO.DeleteNotificationTemplateDraftInternal>>
    {
        public OPDeleteNotificationTemplateDraft(DTO.DeleteNotificationTemplateDraftInternal parameter) 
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

            var draft = modelInterface.GetNotificationTemplateDraft(Parameter.NotificationTemplateDraftId);
            var notification = modelInterface.GetNotification(draft.NotificationID);
            var languageIsoCode = modelInterface.GetLanguageIsoCode(draft.LanguageID);

            modelInterface.DeleteNotificationTemplateDraft(
                Parameter.NotificationTemplateDraftId,
                UserContext.UserName,
                Parameter.IsScoped);

            OperatorAreaNotificationsHelper.SendNotification(ParentWorkflow,
                OperatorAreaNotificationsTypes.DeleteNotificationTemplateDraft,
                new {
                    user = UserContext.UserName,
                    sessionId = ParentWorkflow?.Message?.SessionID,
                    channel = ((DeliveryChannels)draft.ChannelID).ToString(),
                    language = languageIsoCode,
                    notificationType = notification.NotificationTypeCode,
                    serviceType = notification.ServiceTypeCode
                });

            Result = new RM.WFDeleteNotificationTemplateDraftResult()
            {
                Success = true
            };
        }
    }
}
