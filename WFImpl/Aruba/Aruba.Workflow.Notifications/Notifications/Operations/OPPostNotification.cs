using System;
using Aruba.Interfaces.Notifications.Model;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Workflow.Notifications.Notifications.Operations
{
    public class OPPostNotification : OperationBase<DTO.PostNotificationInternal, RM.WFPostNotificationInternalResult, NullWorkflowOperationValidator<DTO.PostNotificationInternal>>
    {
        public OPPostNotification(DTO.PostNotificationInternal parameter) : base(parameter)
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

            var notificationType = modelInterface.GetNotificationType(Parameter.NotificationTypeID);
            var serviceType = modelInterface.GetServiceTypeDetails(Parameter.ServiceTypeID);

            var postNotificationResult = modelInterface.PostNotification(
                Parameter.ServiceTypeID,
                Parameter.NotificationTypeID,
                Parameter.Description,
                Parameter.Priority,
                Parameter.QueueID,
                Parameter.MaxRetries,
                Parameter.CertificationType,
                Parameter.Senders,
                Parameter.Parameters,
                UserContext.UserName,
                Parameter.IsScoped);

            OperatorAreaNotificationsHelper.SendNotification(ParentWorkflow,
                OperatorAreaNotificationsTypes.PostNotification,
                new {
                    user = UserContext.UserName,
                    sessionId = ParentWorkflow?.Message?.SessionID,
                    notificationType = notificationType.NotificationTypeCode,
                    serviceType = serviceType.ServiceTypeCode
                });

            OperatorAreaNotificationsHelper.SendReleaseUpdatedNotificationsIfNeeded(ParentWorkflow, UserContext.UserName, postNotificationResult.UpdatedReleases);

            Result = new RM.WFPostNotificationInternalResult()
            {
                Success = true,
                InsertedID = postNotificationResult.InsertedId
            };
        }
    }
}
