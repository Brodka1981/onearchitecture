using System;
using Aruba.Interfaces.Notifications.Model;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Workflow.Notifications.Notifications.Operations
{
    public class OPPostReleaseNotification
        : OperationBase<DTO.PostReleaseNotification,
                        RM.WFPostReleaseNotificationResult, 
                        NullWorkflowOperationValidator<DTO.PostReleaseNotification>>
    {
        public OPPostReleaseNotification(DTO.PostReleaseNotification parameter) : base(parameter)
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
            var releaseNotificationId = modelInterface.PostReleaseNotification(Parameter.ReleaseId,
                Parameter.ServiceTypeCode, Parameter.NotificationTypeCode);

            var releaseNotificationDetails = modelInterface.GetReleaseNotificationDetails(releaseNotificationId);

            OperatorAreaNotificationsHelper.SendNotification(ParentWorkflow,
                OperatorAreaNotificationsTypes.PostReleaseNotification,
                new
                {
                    user = UserContext.UserName,
                    sessionId = ParentWorkflow?.Message?.SessionID,
                    notificationType = Parameter.NotificationTypeCode,
                    release = releaseNotificationDetails.ReleaseName,
                    serviceType = releaseNotificationDetails.ServiceTypeCode
                });

            Result = new RM.WFPostReleaseNotificationResult()
            {
                Success = true,
                ReleaseNotificationId = releaseNotificationId
            };
        }
    }
}
