using Aruba.Business.DTO;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow.Connectivity
{
    [TestClass]
    public class UnitTest_WFProcessFiberXboxGamePassVouchers : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFGenerateFiberXboxGamePassVoucher_OK()
        {
            var request = new ProcessFiberXboxGamePassVouchersParameter
            {
                ProcessOrders = true,
                ProcessRetries = false
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFProcessFiberXboxGamePassVouchers(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}