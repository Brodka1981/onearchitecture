using System;
using Aruba.Interfaces.Notifications.Model;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Workflow.Notifications.Notifications.Operations
{
    public class OPDeleteRelease 
        : OperationBase<DTO.DeleteRelease,
                        RM.WFDeleteReleaseResult, 
                        NullWorkflowOperationValidator<DTO.DeleteRelease>>
    {
        public OPDeleteRelease(DTO.DeleteRelease parameter) : base(parameter)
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

            var release = modelInterface.GetReleaseDetails(releaseId: Parameter.ReleaseId);

            modelInterface.DeleteRelease(Parameter.ReleaseId);

            OperatorAreaNotificationsHelper.SendNotification(ParentWorkflow,
                OperatorAreaNotificationsTypes.DeleteRelease,
                new
                {
                    user = UserContext.UserName,
                    sessionId = ParentWorkflow?.Message?.SessionID,
                    release = release.ReleaseName
                });

            Result = new RM.WFDeleteReleaseResult()
            {
                Success = true
            };
        }
    }
}
