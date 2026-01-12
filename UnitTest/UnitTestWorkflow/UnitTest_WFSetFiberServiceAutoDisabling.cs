using Aruba.Business.DTO;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFSetFiberServiceAutoDisabling : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFSetFiberServiceAutoDisabling_OK()
        {
            var request = new SetFiberAutoDisablingRequest
            {
                ServiceId = 2218420,
                IsAutoSuspensionEnabled = true,
                IsAutoDeactivationEnabled = null
                //AutoDeactivationEnabled = true
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFSetFiberServiceAutoDisabling(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}