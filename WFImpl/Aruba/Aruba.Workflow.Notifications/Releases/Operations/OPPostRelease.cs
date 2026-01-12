using System;
using Aruba.Interfaces.Notifications.Model;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Workflow.Notifications.Notifications.Operations
{
    public class OPPostRelease 
        : OperationBase<DTO.PostRelease,
                        RM.WFPostReleaseResult, 
                        NullWorkflowOperationValidator<DTO.PostRelease>>
    {
        public OPPostRelease(DTO.PostRelease parameter) : base(parameter)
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
            var releaseId = modelInterface.PostRelease(Parameter.ReleaseName, Parameter.StatusId,
                Parameter.ReleaseCode, Parameter.Description, Parameter.ExternalUrl);

            OperatorAreaNotificationsHelper.SendNotification(ParentWorkflow,
                OperatorAreaNotificationsTypes.PostRelease,
                new
                {
                    user = UserContext.UserName,
                    sessionId = ParentWorkflow?.Message?.SessionID,
                    release = Parameter.ReleaseName
                });

            Result = new RM.WFPostReleaseResult()
            {
                Success = true,
                ReleaseId = releaseId
            };
        }
    }
}
