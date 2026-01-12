using Aruba.Business.DTO;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow.Connectivity
{
    [TestClass]
    public class UnitTest_WFSetFiberServiceDeactivationReason : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFSetFiberServiceDeactivationReason_OK()
        {
            var request = new SetFiberDeactivationReasonRequest
            {
                ServiceId = 2218420,
                Reason = Aruba.Business.DTO.Enums.FiberServiceDeactivationReason.Withdrawal
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFSetFiberServiceDeactivationReason(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}