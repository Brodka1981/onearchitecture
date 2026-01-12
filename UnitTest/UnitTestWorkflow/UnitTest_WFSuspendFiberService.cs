using Aruba.Business.DTO;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFSuspendFiberService : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFSuspendFiberService_OK()
        {
            var parameters = new SuspendFiberServiceRequest
            {
                ServiceId = 2214179,
                IsAutomaticOperation = false,
                Operator = "unit.test",
                Note = "Some test note (Test_WFSuspendFiberService_OK)."
            };

            var messageBrokerRequest = GetMessageBrokerRequest(parameters);
            var workflow = new WFSuspendFiberService(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}