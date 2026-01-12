using Aruba.Business.DTO;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFUpdateFiberRouterReturn : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFUpdateFiberRouterReturn_OK()
        {
            var request = new UpdateFiberRouterReturnRequest
            {
                RouterReturnId = 14,
                ChangeNumber = 10,
                RouterReturnEventType = Aruba.Business.DTO.Enums.FiberServiceEventType.RouterReturnReservedPickup,
                PickupCode = "XDT123"
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFUpdateFiberRouterReturn(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}