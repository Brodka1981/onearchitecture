using System;
using Aruba.Interfaces.Notifications.Model;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Workflow.Notifications.Notifications.Operations
{
    public class OPPostResource 
        : OperationBase<DTO.PostResource,
                        RM.WFPostResourceResult, 
                        NullWorkflowOperationValidator<DTO.PostResource>>
    {
        public OPPostResource(DTO.PostResource parameter) : base(parameter)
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
            var postResourceResult = modelInterface.PostResource(Parameter.ResourceName, Parameter.ResourceUrl);

            OperatorAreaNotificationsHelper.SendNotification(ParentWorkflow,
                OperatorAreaNotificationsTypes.PostResource,
                new {
                    user = UserContext.UserName,
                    sessionId = ParentWorkflow?.Message?.SessionID,
                    resource = Parameter.ResourceName
                });

            OperatorAreaNotificationsHelper.SendReleaseUpdatedNotificationsIfNeeded(ParentWorkflow, UserContext.UserName, postResourceResult.UpdatedReleases);

            Result = new RM.WFPostResourceResult()
            {
                Success = true,
                InsertedID = postResourceResult.InsertedId
            };
        }
    }
}
