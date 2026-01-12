using Aruba.Business.DTO;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFPerformFiberPostDeliveryCheck : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFPerformFiberPostDeliveryCheck_OK()
        {
            var parameters = new PerformFiberPostDeliveryCheckRequest
            {
                ServiceId = 2211798
            };

            var messageBrokerRequest = GetMessageBrokerRequest(parameters);
            var workflow = new WFPerformFiberPostDeliveryCheck(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}