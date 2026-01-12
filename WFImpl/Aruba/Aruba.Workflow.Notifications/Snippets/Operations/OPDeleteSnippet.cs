using System;
using Aruba.Interfaces.Notifications.Model;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Workflow.Notifications.Snippets.Operations
{
    public class OPDeleteSnippet : OperationBase<DTO.DeleteSnippet, 
        RM.WFDeleteSnippetResult, NullWorkflowOperationValidator<DTO.DeleteSnippet>>
    {
        public OPDeleteSnippet(DTO.DeleteSnippet parameter) : base(parameter)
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

            var snippet = modelInterface.GetSnippet(Parameter.SnippetID);

            var updatedReleases = modelInterface.DeleteSnippet(Parameter.SnippetID, Parameter.Note, UserContext.UserName);

            OperatorAreaNotificationsHelper.SendNotification(ParentWorkflow,
                OperatorAreaNotificationsTypes.DeleteSnippet,
                new
                {
                    user = UserContext.UserName,
                    sessionId = ParentWorkflow?.Message?.SessionID,
                    snippet = snippet.SnippetName
                });

            OperatorAreaNotificationsHelper.SendReleaseUpdatedNotificationsIfNeeded(ParentWorkflow, UserContext.UserName, updatedReleases);

            Result = new RM.WFDeleteSnippetResult()
            {
                Success = true,
            };
        }
    }
}
