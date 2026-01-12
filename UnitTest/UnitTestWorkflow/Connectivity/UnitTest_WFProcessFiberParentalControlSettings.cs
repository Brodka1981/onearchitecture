using Aruba.Business.DTO;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFProcessFiberParentalControlSettings : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFProcessFiberParentalControlSettings_OK()
        {
            var request = new ProcessFiberParentalControlSettingsParameter();

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFProcessFiberParentalControlSettings(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}