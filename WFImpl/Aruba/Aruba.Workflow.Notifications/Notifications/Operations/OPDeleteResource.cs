using System;
using Aruba.Interfaces.Notifications.Model;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Workflow.Notifications.Notifications.Operations
{
    public class OPDeleteResource : OperationBase<DTO.DeleteResourceInternal, 
        RM.WFDeleteResourceResult, NullWorkflowOperationValidator<DTO.DeleteResourceInternal>>
    {
        public OPDeleteResource(DTO.DeleteResourceInternal parameter) : base(parameter)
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

            var resource = modelInterface.GetResourceDetails(Parameter.ResourceId);

            var updatedReleases = modelInterface.DeleteResource(Parameter.ResourceId, UserContext.UserName);

            OperatorAreaNotificationsHelper.SendNotification(ParentWorkflow,
                OperatorAreaNotificationsTypes.DeleteResource,
                new {
                    user = UserContext.UserName,
                    sessionId = ParentWorkflow?.Message?.SessionID,
                    resource = resource.ResourceName
                });

            OperatorAreaNotificationsHelper.SendReleaseUpdatedNotificationsIfNeeded(ParentWorkflow, UserContext.UserName, updatedReleases);

            Result = new RM.WFDeleteResourceResult()
            {
                Success = true,
            };
        }
    }
}
