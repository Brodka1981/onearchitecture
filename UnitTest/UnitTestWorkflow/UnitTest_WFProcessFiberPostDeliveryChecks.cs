using Aruba.Business.DTO;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFProcessFiberPostDeliveryChecks : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFProcessFiberPostDeliveryChecks_OK()
        {
            var parameters = new ProcessFiberPostDeliveryChecksParameter();

            var messageBrokerRequest = GetMessageBrokerRequest(parameters);
            var workflow = new WFProcessFiberPostDeliveryChecks(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}