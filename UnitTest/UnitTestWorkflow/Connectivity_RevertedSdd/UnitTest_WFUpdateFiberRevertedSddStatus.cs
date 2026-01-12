using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFUpdateFiberRevertedSddStatus : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFUpdateFiberRevertedSddStatus_OK()
        {
            var parameters = new UpdateFiberRevertedSddStatusRequest
            {
                OrderId = 88680082,
                IsProcessed = true
            };

            var messageBrokerRequest = GetMessageBrokerRequest(parameters);
            var workflow = new WFUpdateFiberRevertedSddStatus(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}