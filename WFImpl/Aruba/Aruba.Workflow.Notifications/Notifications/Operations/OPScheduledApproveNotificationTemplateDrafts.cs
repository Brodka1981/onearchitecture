using System;
using System.Collections.Generic;
using Aruba.Business.Notifications.Model.DeliveryProvider;
using Aruba.Interfaces.Notifications.Model;
using Aruba.Interfaces.Notifications.Model.Extensions;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Workflow.Notifications.Notifications.Operations
{
    public class OPScheduledApproveNotificationTemplateDrafts
        : OperationBase<DTO.WFScheduledApproveNotificationTemplateDraftsInternal,
                        RM.WFScheduledApproveNotificationTemplateDraftsResult,
                        NullWorkflowOperationValidator<DTO.WFScheduledApproveNotificationTemplateDraftsInternal>>
    {
        public OPScheduledApproveNotificationTemplateDrafts(DTO.WFScheduledApproveNotificationTemplateDraftsInternal parameter)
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

            List<RM.NotificationTemplateDraft> approvedDrafts = new List<RM.NotificationTemplateDraft>();
            List<RM.RejectedDraftInfo> rejectedDrafts = new List<RM.RejectedDraftInfo>();
            RM.NotificationTemplateDraft currentDraft = null;

            while ((currentDraft = modelInterface.ApprovingNextNotificationTemplateDraft()) != null)
            {
                var notification = modelInterface.GetNotification(currentDraft.NotificationID);
                var languageIsoCode = modelInterface.GetLanguageIsoCode(currentDraft.LanguageID);

                try
                {
                    if (currentDraft.Attachments != null)
                        currentDraft.Attachments.ForEach(AttachmentsHelper.ValidateAttachment);

                    modelInterface.ApproveNotificationTemplateDraft(
                        currentDraft.NotificationTemplateDraftID,
                        note: null,
                        postponedApproved: true,
                        postponedToUtc: null);

                    approvedDrafts.Add(currentDraft);
                    
                    OperatorAreaNotificationsHelper.SendNotification(ParentWorkflow,
                        OperatorAreaNotificationsTypes.ScheduledApproveNotificationTemplateDrafts,
                        new
                        {                            
                            user = currentDraft.ModifiedBy,
                            sessionId = "nosession",
                            channel = ((DeliveryChannels)currentDraft.ChannelID).ToString(),
                            channelId = currentDraft.ChannelID,                            
                            language = languageIsoCode,
                            languageId = currentDraft.LanguageID,
                            notificationType = notification.NotificationTypeCode,
                            serviceType = notification.ServiceTypeCode
                        });
                }
                catch (WorkflowOperationException ex)
                {
                    string errorMsg = ex.GetDescription();

                    try
                    {
                        modelInterface.RejectNotificationTemplateDraft(
                            currentDraft.NotificationTemplateDraftID,
                            note: errorMsg,
                            userName: null,
                            checkScope: false);

                        OperatorAreaNotificationsHelper.SendNotification(ParentWorkflow,
                            OperatorAreaNotificationsTypes.ScheduledRejectNotificationTemplateDrafts,
                            new
                            {
                                sessionId = "nosession",
                                channel = ((DeliveryChannels)currentDraft.ChannelID).ToString(),
                                draftId = currentDraft.NotificationTemplateDraftID,
                                language = languageIsoCode,
                                notificationType = notification.NotificationTypeCode,
                                serviceType = notification.ServiceTypeCode
                            });
                    }
                    catch (WorkflowOperationException iex)
                    {
                        errorMsg = string.Format("{0}\r\n\r\nReject unsuccessful: {1}", errorMsg, iex.GetDescription());
                    }

                    rejectedDrafts.Add(new RM.RejectedDraftInfo
                    {
                        Draft = currentDraft,
                        ErrorMessage = errorMsg
                    });
                }
            }

            Result = new RM.WFScheduledApproveNotificationTemplateDraftsResult()
            {
                Success = true,
                ApprovedDrafts = approvedDrafts,
                RejectedDrafts = rejectedDrafts
            };
        }
    }
}
