using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFUpdateFiberRouterDeliveryStatus : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFUpdateFiberRouterDeliveryStatus_OK()
        {
            var request = new UpdateFiberRouterDeliveryStatusRequest
            {
                ServiceId = 123456,
                Status = FiberServiceWorkOrderStatus.RouterDeliveryCompleted
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFUpdateFiberRouterDeliveryStatus(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}