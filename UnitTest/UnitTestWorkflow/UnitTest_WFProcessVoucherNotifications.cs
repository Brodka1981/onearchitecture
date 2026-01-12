using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFProcessVoucherNotifications : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFProcessVoucherNotifications_OK()
        {
            // Instantiate workflow
            var parameter = new ProcessVoucherNotificationsParameter();
            // parameter.FiberServiceVoucherTypeId = 3;

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(parameter, "Aruba", "admin-infrastructure@aruba.it");
            var workflow = new WFProcessVoucherNotifications(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
