using System;
using Aruba.Interfaces.Notifications.Model;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;
using Aruba.Interfaces.Notifications.Model.Extensions;

namespace Aruba.Workflow.Notifications.MasterTemplates.Operations
{
    public class OPPutMasterTemplate : OperationBase<DTO.PutMasterTemplate, 
        RM.WFPutMasterTemplateResult, NullWorkflowOperationValidator<DTO.PutMasterTemplate>>
    {
        public OPPutMasterTemplate(DTO.PutMasterTemplate parameter) : base(parameter)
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
            var updatedReleases = modelInterface.PutMasterTemplate(Parameter.MasterTemplateID,
                Parameter.MasterTemplateName,
                Parameter.Description,
                Parameter.TemplateContent,
                Parameter.Note,
                Parameter.GetTemplateResourcesAsPipedString(),
                UserContext.UserName);

            OperatorAreaNotificationsHelper.SendNotification(ParentWorkflow,
                OperatorAreaNotificationsTypes.PutMasterTemplate,
                new {
                    user = UserContext.UserName,
                    sessionId = ParentWorkflow?.Message?.SessionID,
                    masterTemplate = Parameter.MasterTemplateName
                });

            OperatorAreaNotificationsHelper.SendReleaseUpdatedNotificationsIfNeeded(ParentWorkflow, UserContext.UserName, updatedReleases);

            Result = new RM.WFPutMasterTemplateResult()
            {
                Success = true,
            };
        }
    }
}
