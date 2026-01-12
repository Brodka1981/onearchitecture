using System;
using Aruba.Interfaces.Notifications.Model;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Workflow.Notifications.Notifications.Operations
{
    public class OPDeleteReleaseNotification
        : OperationBase<DTO.DeleteReleaseNotification,
                        RM.WFDeleteReleaseNotificationResult, 
                        NullWorkflowOperationValidator<DTO.DeleteReleaseNotification>>
    {
        public OPDeleteReleaseNotification(DTO.DeleteReleaseNotification parameter) : base(parameter)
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

            var releaseNotificationDetails = modelInterface.GetReleaseNotificationDetails(Parameter.ReleaseNotificationId);

            modelInterface.DeleteReleaseNotification(Parameter.ReleaseNotificationId);

            OperatorAreaNotificationsHelper.SendNotification(ParentWorkflow,
                OperatorAreaNotificationsTypes.DeleteReleaseNotification,
                new
                {
                    user = UserContext.UserName,
                    sessionId = ParentWorkflow?.Message?.SessionID,
                    notificationType = releaseNotificationDetails.NotificationTypeCode,
                    release = releaseNotificationDetails.ReleaseName,
                    serviceType = releaseNotificationDetails.ServiceTypeCode
                });

            Result = new RM.WFDeleteReleaseNotificationResult()
            {
                Success = true
            };
        }
    }
}
