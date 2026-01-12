using System;
using Aruba.Interfaces.Notifications.Model;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Workflow.Notifications.Notifications.Operations
{
    public class OPDeleteNotification : OperationBase<DTO.DeleteNotificationInternal, RM.WFDeleteNotificationTypeResult, NullWorkflowOperationValidator<DTO.DeleteNotificationInternal>>
    {
        public OPDeleteNotification(DTO.DeleteNotificationInternal parameter) : base(parameter)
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

            var notification = modelInterface.GetNotification(Parameter.NotificationID);

            modelInterface.DeleteNotification(
                Parameter.NotificationID, 
                UserContext.UserName, 
                Parameter.IsScoped);

            OperatorAreaNotificationsHelper.SendNotification(ParentWorkflow,
                OperatorAreaNotificationsTypes.DeleteNotification,
                new
                {
                    user = UserContext.UserName,
                    sessionId = ParentWorkflow?.Message?.SessionID,
                    notificationType = notification.NotificationTypeCode,
                    serviceType = notification.ServiceTypeCode
                });

            Result = new RM.WFDeleteNotificationTypeResult()
            {
                Success = true,
                DeletedID = Parameter.NotificationID
            };
        }
    }
}
