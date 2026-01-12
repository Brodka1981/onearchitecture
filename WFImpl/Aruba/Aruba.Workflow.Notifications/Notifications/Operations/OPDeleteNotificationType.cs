using System;
using Aruba.Interfaces.Notifications.Model;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Workflow.Notifications.Notifications.Operations
{
    public class OPDeleteNotificationType : OperationBase<DTO.DeleteNotificationTypeInternal, RM.WFDeleteNotificationTypeResult, NullWorkflowOperationValidator<DTO.DeleteNotificationTypeInternal>>
    {
        public OPDeleteNotificationType(DTO.DeleteNotificationTypeInternal parameter) : base(parameter)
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

            modelInterface.DeleteNotificationType(Parameter.NotificationTypeID);

            OperatorAreaNotificationsHelper.SendNotification(ParentWorkflow,
                OperatorAreaNotificationsTypes.DeleteNotificationType,
                new {
                    user = UserContext.UserName,
                    sessionId = ParentWorkflow?.Message?.SessionID,
                    notificationType = notificationType.NotificationTypeCode
                });

            Result = new RM.WFDeleteNotificationTypeResult()
            {
                Success = true,
                DeletedID = Parameter.NotificationTypeID
            };
        }
    }
}
