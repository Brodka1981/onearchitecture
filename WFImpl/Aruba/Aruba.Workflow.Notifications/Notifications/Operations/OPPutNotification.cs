using System;
using Aruba.Interfaces.Notifications.Model;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Workflow.Notifications.Notifications.Operations
{
    public class OPPutNotification : OperationBase<DTO.PutNotificationInternal, RM.WFPutNotificationInternalResult, NullWorkflowOperationValidator<DTO.PutNotificationInternal>>
    {
        public OPPutNotification(DTO.PutNotificationInternal parameter) : base(parameter)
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

            var updatedReleases = modelInterface.PutNotification(
                Parameter.NotificationID,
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

            var notificationType = modelInterface.GetNotificationType(Parameter.NotificationTypeID);
            var serviceType = modelInterface.GetServiceTypeDetails(Parameter.ServiceTypeID);

            OperatorAreaNotificationsHelper.SendNotification(ParentWorkflow,
                OperatorAreaNotificationsTypes.PutNotification,
                new
                {
                    user = UserContext.UserName,
                    sessionId = ParentWorkflow?.Message?.SessionID,
                    notificationType = notificationType.NotificationTypeCode,
                    serviceType = serviceType.ServiceTypeCode
                });

            OperatorAreaNotificationsHelper.SendReleaseUpdatedNotificationsIfNeeded(ParentWorkflow, UserContext.UserName, updatedReleases);

            Result = new RM.WFPutNotificationInternalResult()
            {
                Success = true
            };
        }
    }
}
