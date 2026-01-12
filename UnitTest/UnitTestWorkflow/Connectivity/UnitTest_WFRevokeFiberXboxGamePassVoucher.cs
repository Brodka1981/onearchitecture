using Aruba.Business.DTO;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow.Connectivity
{
    [TestClass]
    public class UnitTest_WFRevokeFiberXboxGamePassVoucher : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFRevokeFiberXboxGamePassVoucher_OK()
        {
            var request = new RevokeFiberXboxGamePassVoucherRequest
            {
                VoucherId = 0
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFRevokeFiberXboxGamePassVoucher(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}