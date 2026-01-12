using Aruba.Business.DTO;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow.Connectivity
{
    [TestClass]
    public class UnitTest_WFOrderFiberXboxGamePassVoucher : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFOrderFiberXboxGamePassVoucher_OK()
        {
            var request = new OrderFiberXboxGamePassVoucherRequest
            {
                ServiceId = 2221375
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFOrderFiberXboxGamePassVoucher(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}