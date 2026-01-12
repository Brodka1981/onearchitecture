using Microsoft.VisualStudio.TestTools.UnitTesting;
using DTO = Aruba.Business.Notifications.Model.DTO;
using WF = Aruba.Workflow.Notifications.Notifications;


namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFScheduledApproveNotificationTemplateDrafts : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFScheduledApproveNotificationTemplateDrafts()
        {
            var wfParams = new DTO.WFScheduledApproveNotificationTemplateDraftsInternal();
            var request = GetMessageBrokerRequest(wfParams, "Aruba", "admin-infrastructure@aruba.it");
            var workflow = new WF.WFScheduledApproveNotificationTemplateDrafts(request);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
