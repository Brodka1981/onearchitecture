using System;
using Aruba.Interfaces.Notifications.Model;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Workflow.Notifications.Notifications.Operations
{
    public class OPPostNotificationType : OperationBase<DTO.PostNotificationType, RM.WFPostNotificationTypeResult, NullWorkflowOperationValidator<DTO.PostNotificationType>>
    {
        public OPPostNotificationType(DTO.PostNotificationType parameter) : base(parameter)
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
            var insertedID = modelInterface.PostNotificationType(Parameter.NotificationTypeCode, Parameter.Description, UserContext.UserName);

            OperatorAreaNotificationsHelper.SendNotification(ParentWorkflow,
                OperatorAreaNotificationsTypes.PostNotificationType,
                new
                {
                    user = UserContext.UserName,
                    sessionId = ParentWorkflow?.Message?.SessionID,
                    notificationType = Parameter.NotificationTypeCode

                });

            Result = new RM.WFPostNotificationTypeResult()
            {
                Success = true,
                InsertedID = insertedID
            };
        }
    }
}
