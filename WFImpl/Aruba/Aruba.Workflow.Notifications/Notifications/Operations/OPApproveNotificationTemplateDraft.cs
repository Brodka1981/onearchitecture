using System;
using System.Linq;
using Aruba.Business.Notifications.Model.DeliveryProvider;
using Aruba.Interfaces.Notifications.Model;
using Aruba.Interfaces.Notifications.Model.Extensions;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Workflow.Notifications.Notifications.Operations
{
    public class OPApproveNotificationTemplateDraft
        : OperationBase<DTO.ApproveNotificationTemplateDraftInternal, 
                        RM.WFApproveNotificationTemplateDraftResult, 
                        NullWorkflowOperationValidator<DTO.ApproveNotificationTemplateDraftInternal>>
    {
        public OPApproveNotificationTemplateDraft(DTO.ApproveNotificationTemplateDraftInternal parameter) 
            : base(parameter)
        {
        }

        public override bool CanRetry { get { return false; } }

        public override bool CanReverse { get { return false; } }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }

        public override void Run()
        {
            var modelInterface = new NOTIFICATIONV2_ModelInterface(UserContext);

            var draft = modelInterface.ApprovingNotificationTemplateDraft(
                Parameter.NotificationTemplateDraftId,
                UserContext.UserName,
                Parameter.IsScoped);

            var notification = modelInterface.GetNotification(draft.NotificationID);
            var languageIsoCode = modelInterface.GetLanguageIsoCode(draft.LanguageID);

            try
            {
                if (draft.Attachments != null)
                    draft.Attachments.ForEach(AttachmentsHelper.ValidateAttachment);

                var updatedReleases = modelInterface.ApproveNotificationTemplateDraft(
                    draft.NotificationTemplateDraftID,
                    note: Parameter.Note,
                    postponedApproved: false,
                    postponedToUtc: Parameter.PostponedToUtc);

                OperatorAreaNotificationsHelper.SendNotification(ParentWorkflow,
                    OperatorAreaNotificationsTypes.ApproveNotificationTemplateDraft,
                    new
                    {
                        user = UserContext.UserName,
                        sessionId = ParentWorkflow?.Message?.SessionID,
                        channel = ((DeliveryChannels)draft.ChannelID).ToString(),
                        draftId = draft.NotificationTemplateDraftID,
                        language = languageIsoCode,
                        notificationType = notification.NotificationTypeCode,
                        serviceType = notification.ServiceTypeCode
                    });

                OperatorAreaNotificationsHelper.SendReleaseUpdatedNotificationsIfNeeded(ParentWorkflow, UserContext.UserName, updatedReleases);
            }
            catch (Exception ex)
            {
                modelInterface.RejectNotificationTemplateDraft(draft.NotificationTemplateDraftID,
                    note: ex.Message,
                    userName: null,
                    checkScope: false);

                OperatorAreaNotificationsHelper.SendNotification(ParentWorkflow,
                    OperatorAreaNotificationsTypes.RejectNotificationTemplateDraft,
                    new
                    {
                        user = UserContext.UserName,
                        sessionId = ParentWorkflow?.Message?.SessionID,
                        channel = ((DeliveryChannels)draft.ChannelID).ToString(),
                        draftId = draft.NotificationTemplateDraftID,
                        language = languageIsoCode,
                        notificationType = notification.NotificationTypeCode,
                        serviceType = notification.ServiceTypeCode
                    });

                throw;
            }

            Result = new RM.WFApproveNotificationTemplateDraftResult()
            {
                Success = true,
                ApprovedDraft = draft
            };
        }
    }
}
