using Aruba.Business.DTO;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFFetchFiberServiceRevertedSddOrders : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFFetchFiberServiceRevertedSddOrders_OK()
        {
            var parameters = new FetchFiberServiceRevertedSddOrdersParameter { };

            var messageBrokerRequest = GetMessageBrokerRequest(parameters);
            var workflow = new WFFetchFiberServiceRevertedSddOrders(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}