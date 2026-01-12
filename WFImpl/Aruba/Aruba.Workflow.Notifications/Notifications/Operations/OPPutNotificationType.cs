using System;
using Aruba.Interfaces.Notifications.Model;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Workflow.Notifications.Notifications.Operations
{
    public class OPPutNotificationType : OperationBase<DTO.PutNotificationType, RM.WFPutNotificationTypeResult, NullWorkflowOperationValidator<DTO.PutNotificationType>>
    {
        public OPPutNotificationType(DTO.PutNotificationType parameter) : base(parameter)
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
            modelInterface.PutNotificationType(Parameter.NotificationTypeID, Parameter.NotificationTypeCode, Parameter.Description, UserContext.UserName);

            OperatorAreaNotificationsHelper.SendNotification(ParentWorkflow,
                OperatorAreaNotificationsTypes.PutNotificationType,
                new
                {
                    user = UserContext.UserName,
                    sessionId = ParentWorkflow?.Message?.SessionID,                    
                    notificationType = Parameter.NotificationTypeCode
                });

            Result = new RM.WFPutNotificationTypeResult()
            {
                Success = true
            };
        }
    }
}
