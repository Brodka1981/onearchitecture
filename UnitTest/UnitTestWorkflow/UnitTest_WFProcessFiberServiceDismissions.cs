using Aruba.Business.DTO;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFProcessFiberServiceDismissions : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFProcessFiberServiceDismissions_OK()
        {
            var parameters = new ProcessFiberServiceDismissionsParameter();

            var messageBrokerRequest = GetMessageBrokerRequest(parameters);
            var workflow = new WFProcessFiberServiceDismissions(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}