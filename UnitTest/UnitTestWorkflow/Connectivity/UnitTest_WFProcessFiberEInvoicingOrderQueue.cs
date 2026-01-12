using Aruba.Business.DTO;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow.Connectivity
{
    [TestClass]
    public class UnitTest_WFProcessFiberEInvoicingOrderQueue : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFProcessFiberEInvoicingOrderQueue_OK()
        {
            var request = new ProcessFiberEInvoicingOrderQueueParameter();

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFProcessFiberEInvoicingOrderQueue(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
