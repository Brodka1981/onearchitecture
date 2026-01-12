using Aruba.Business.Notifications.Model.Common;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Notifications.Model;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Workflow.Notifications
{
    public sealed class OperatorAreaNotificationsTypes
    {
        public static readonly OperatorAreaNotificationsTypes PutSnippet = new OperatorAreaNotificationsTypes("PutSnippet");
        public static readonly OperatorAreaNotificationsTypes PostSnippet = new OperatorAreaNotificationsTypes("PostSnippet");
        public static readonly OperatorAreaNotificationsTypes DeleteSnippet = new OperatorAreaNotificationsTypes("DeleteSnippet");
        public static readonly OperatorAreaNotificationsTypes PutServiceType = new OperatorAreaNotificationsTypes("PutServiceType");
        public static readonly OperatorAreaNotificationsTypes PostServiceTypeUser = new OperatorAreaNotificationsTypes("PostServiceTypeUser");
        public static readonly OperatorAreaNotificationsTypes PostServiceType = new OperatorAreaNotificationsTypes("PostServiceType");
        public static readonly OperatorAreaNotificationsTypes DeleteServiceTypeUser = new OperatorAreaNotificationsTypes("DeleteServiceTypeUser");
        public static readonly OperatorAreaNotificationsTypes DeleteServiceType = new OperatorAreaNotificationsTypes("DeleteServiceType");
        public static readonly OperatorAreaNotificationsTypes PutRelease = new OperatorAreaNotificationsTypes("PutRelease");
        public static readonly OperatorAreaNotificationsTypes PostReleaseNotification = new OperatorAreaNotificationsTypes("PostReleaseNotification");
        public static readonly OperatorAreaNotificationsTypes PostRelease = new OperatorAreaNotificationsTypes("PostRelease");
        public static readonly OperatorAreaNotificationsTypes DeleteReleaseNotification = new OperatorAreaNotificationsTypes("DeleteReleaseNotification");
        public static readonly OperatorAreaNotificationsTypes DeleteRelease = new OperatorAreaNotificationsTypes("DeleteRelease");
        public static readonly OperatorAreaNotificationsTypes ScheduledApproveNotificationTemplateDrafts = new OperatorAreaNotificationsTypes("ScheduledApproveNotificationTemplateDrafts");
        public static readonly OperatorAreaNotificationsTypes SaveNotificationTemplates = new OperatorAreaNotificationsTypes("SaveNotificationTemplates");
        public static readonly OperatorAreaNotificationsTypes RejectNotificationTemplateDraft = new OperatorAreaNotificationsTypes("RejectNotificationTemplateDraft");
        public static readonly OperatorAreaNotificationsTypes PutResource = new OperatorAreaNotificationsTypes("PutResource");
        public static readonly OperatorAreaNotificationsTypes PutNotificationType = new OperatorAreaNotificationsTypes("PutNotificationType");
        public static readonly OperatorAreaNotificationsTypes PutNotificationTemplateDraft = new OperatorAreaNotificationsTypes("PutNotificationTemplateDraft");
        public static readonly OperatorAreaNotificationsTypes PutNotificationTemplate = new OperatorAreaNotificationsTypes("PutNotificationTemplate");
        public static readonly OperatorAreaNotificationsTypes PutNotification = new OperatorAreaNotificationsTypes("PutNotification");
        public static readonly OperatorAreaNotificationsTypes PostResource = new OperatorAreaNotificationsTypes("PostResource");
        public static readonly OperatorAreaNotificationsTypes PostNotificationType = new OperatorAreaNotificationsTypes("PostNotificationType");
        public static readonly OperatorAreaNotificationsTypes PostNotificationTemplateDraft = new OperatorAreaNotificationsTypes("PostNotificationTemplateDraft");
        public static readonly OperatorAreaNotificationsTypes PostNotificationTemplate = new OperatorAreaNotificationsTypes("PostNotificationTemplate");
        public static readonly OperatorAreaNotificationsTypes PostNotification = new OperatorAreaNotificationsTypes("PostNotification");
        public static readonly OperatorAreaNotificationsTypes DeleteResource = new OperatorAreaNotificationsTypes("DeleteResource");
        public static readonly OperatorAreaNotificationsTypes DeleteNotificationType = new OperatorAreaNotificationsTypes("DeleteNotificationType");
        public static readonly OperatorAreaNotificationsTypes DeleteNotificationTemplateDraft = new OperatorAreaNotificationsTypes("DeleteNotificationTemplateDraft");
        public static readonly OperatorAreaNotificationsTypes DeleteNotificationTemplate = new OperatorAreaNotificationsTypes("DeleteNotificationTemplate");
        public static readonly OperatorAreaNotificationsTypes DeleteNotification = new OperatorAreaNotificationsTypes("DeleteNotification");
        public static readonly OperatorAreaNotificationsTypes ApproveNotificationTemplateDraft = new OperatorAreaNotificationsTypes("ApproveNotificationTemplateDraft");
        public static readonly OperatorAreaNotificationsTypes PutDeliveryProvider = new OperatorAreaNotificationsTypes("PutDeliveryProvider");
        public static readonly OperatorAreaNotificationsTypes PostDeliveryProvider = new OperatorAreaNotificationsTypes("PostDeliveryProvider");
        public static readonly OperatorAreaNotificationsTypes DeleteDeliveryProvider = new OperatorAreaNotificationsTypes("DeleteDeliveryProvider");
        public static readonly OperatorAreaNotificationsTypes PutMasterTemplate = new OperatorAreaNotificationsTypes("PutMasterTemplate");
        public static readonly OperatorAreaNotificationsTypes PostMasterTemplate = new OperatorAreaNotificationsTypes("PostMasterTemplate");
        public static readonly OperatorAreaNotificationsTypes DeleteMasterTemplate = new OperatorAreaNotificationsTypes("DeleteMasterTemplate");
        public static readonly OperatorAreaNotificationsTypes ScheduledRejectNotificationTemplateDrafts = new OperatorAreaNotificationsTypes("ScheduledRejectNotificationTemplateDrafts");
        public static readonly OperatorAreaNotificationsTypes CheckForNewReleases = new OperatorAreaNotificationsTypes("CheckForNewReleases");

        #region Do Not Modify

        public string NotificationTypeCode { get; private set; }

        private OperatorAreaNotificationsTypes(string notificationTypeCode)
        {
            NotificationTypeCode = notificationTypeCode;
        }

        #endregion
    }

    public static class OperatorAreaNotificationsHelper
    {
        static string Environment
        {
            get
            {
                return ConfigurationManager.AppSettings["Environment"];
            }
        }

        private static Dictionary<string, object> UpperCaseObjectProperties(object o)
        {
            return o.GetType()
                .GetProperties()
                .ToDictionary(
                    keySelector: pi => pi.Name.ToUpperInvariant(),
                    elementSelector: pi => pi.GetValue(o)
                );
        }

        public static void SendNotification(IWorkflowBase wf, OperatorAreaNotificationsTypes notificationType, object parameters)
        {
            if (string.IsNullOrEmpty(Environment))
                return; // do nothing

            var dto = new DTO.SendNotification
            {
                ServiceTypeCode = ServiceTypeCodes.NotificationsV2,
                Recipients = new List<DTO.Recipient>
                {
                    new DTO.Recipient(){
                        AddressType = RecipientTypes.TYPE_TOPIC,
                        Address = Topics.NotificationsV2
                    }
                },
                NotificationTypeCode = notificationType.NotificationTypeCode,
                Parameters = new DTO.SendNotificationParametersCollection()
            };

            var pars = new List<WebApi.Client.Notifications.Parameter>();
            pars.Add(new WebApi.Client.Notifications.Parameter("ENVIRONMENT", Environment));
            pars.Add(new WebApi.Client.Notifications.Parameter("TIMESTAMP", DateTime.UtcNow));

            // adding dynamic parameters
            pars.AddRange(
                parameters.GetType()
                   .GetProperties()
                   .Select(pi =>
                   {
                       var pVal = pi.GetValue(parameters);
                       if (pVal != null && pVal is Array) // array param
                       {
                           var upperCaseArrayObjs =
                               ((Array)pVal)
                                   .Cast<object>()
                                   .Select(UpperCaseObjectProperties)
                                   .ToArray();


                           return new WebApi.Client.Notifications.Parameter(pi.Name.ToUpperInvariant(), upperCaseArrayObjs);
                       }
                       return new WebApi.Client.Notifications.Parameter(pi.Name.ToUpperInvariant(), pVal);
                   })
            );
            dto.Parameters.AddRange(pars.Select(p => new DTO.SendNotificationParameter { ParameterName = p.ParameterName, ParameterValue = p.ParameterValue }));

            var userContext = new UserContext()
            {
                UserName = "notifications-system"
            };

            var sendNotificationBL = new SendNotificationBL(userContext);
            var sendNotificationInternal = sendNotificationBL.BuildSendNotificationWorkflowDTO(dto);
            sendNotificationBL.Dispatch(sendNotificationInternal, (request) =>
            {
                var response = wf.ExecuteWorkflowAsync(
                                workflowClassAssembly: request.WorkflowClassAssembly,
                                workflowClassName: request.WorkflowClassName,
                                par: request.Value,
                                isVolatile: request.IsVolatile);

                return new SendNotificationBL.DispatchExecuteResponse
                {
                    Success = response.Success,
                    MessageId = response.MessageId
                };
            });
        }

        public static void SendReleaseUpdatedNotificationsIfNeeded(IWorkflowBase wf, string userName, List<RM.UpdatedRelease> updatedReleases)
        {
            if (updatedReleases == null || !updatedReleases.Any())
                return;

            foreach (var rel in updatedReleases)
            {
                SendNotification(wf, OperatorAreaNotificationsTypes.PutRelease, new
                {
                    user = userName,
                    sessionId = wf.Message?.SessionID,
                    release = rel.ReleaseName
                });
            }
        }
    }
}
