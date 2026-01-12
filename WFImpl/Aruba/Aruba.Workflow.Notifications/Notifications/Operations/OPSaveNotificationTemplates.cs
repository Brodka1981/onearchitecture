using Aruba.Business.Notifications.Model.DeliveryProvider;
using Aruba.Interfaces.Notifications.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Workflow.Notifications.Notifications.Operations
{
    public class OPSaveNotificationTemplates :
        OperationBase<List<DTO.SaveNotificationTemplateItemInternal>,
            RM.WFSaveNotificationTemplatesResult,
            NullWorkflowOperationValidator<List<DTO.SaveNotificationTemplateItemInternal>>>
    {
        public OPSaveNotificationTemplates(List<DTO.SaveNotificationTemplateItemInternal> parameter) : base(parameter)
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

            var updatedReleases = modelInterface.SaveNotificationTemplates(Parameter);

            if (Parameter.Any())
            {
                var notification = modelInterface.GetNotification(Parameter.First().NotificationID);
                var templates =
                    Parameter.Select(t =>
                    {
                        var languageIsoCode = modelInterface.GetLanguageIsoCode(t.LanguageID);
                        return new
                        {
                            channel = ((DeliveryChannels)t.ChannelID).ToString(),
                            language = languageIsoCode
                        };
                    }).ToArray();

                OperatorAreaNotificationsHelper.SendNotification(ParentWorkflow,
                    OperatorAreaNotificationsTypes.SaveNotificationTemplates,
                    new
                    {
                        user = UserContext.UserName,
                        sessionId = ParentWorkflow?.Message?.SessionID,                        
                        notificationType = notification.NotificationTypeCode,
                        serviceType = notification.ServiceTypeCode,
                        templates = templates
                    });

                OperatorAreaNotificationsHelper.SendReleaseUpdatedNotificationsIfNeeded(ParentWorkflow, UserContext.UserName, updatedReleases);
            }

            Result = new RM.WFSaveNotificationTemplatesResult()
            {
                Success = true
            };
        }
    }
}
