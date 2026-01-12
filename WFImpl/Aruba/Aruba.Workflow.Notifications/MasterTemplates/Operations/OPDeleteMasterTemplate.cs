using Aruba.Interfaces.Notifications.Model;
using System;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Workflow.Notifications.MasterTemplates.Operations
{
    public class OPDeleteMasterTemplate : OperationBase<DTO.DeleteMasterTemplate,
        RM.WFDeleteMasterTemplateResult, NullWorkflowOperationValidator<DTO.DeleteMasterTemplate>>
    {
        public OPDeleteMasterTemplate(DTO.DeleteMasterTemplate parameter) : base(parameter)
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

            var masterTemplate = modelInterface.GetMasterTemplate(Parameter.MasterTemplateID);

            var updatedReleases = modelInterface.DeleteMasterTemplate(Parameter.MasterTemplateID, Parameter.Note, UserContext.UserName);

            OperatorAreaNotificationsHelper.SendNotification(ParentWorkflow,
                OperatorAreaNotificationsTypes.DeleteMasterTemplate,
                new {
                    user = UserContext.UserName,
                    sessionId = ParentWorkflow?.Message?.SessionID,
                    masterTemplate = masterTemplate.MasterTemplateName
                });

            OperatorAreaNotificationsHelper.SendReleaseUpdatedNotificationsIfNeeded(ParentWorkflow, UserContext.UserName, updatedReleases);

            Result = new RM.WFDeleteMasterTemplateResult()
            {
                Success = true,
                DeletedMasterTemplateID = Parameter.MasterTemplateID
            };
        }
    }
}
