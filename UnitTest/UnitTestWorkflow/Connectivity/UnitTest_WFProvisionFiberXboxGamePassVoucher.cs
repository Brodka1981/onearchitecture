using Aruba.Business.DTO;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow.Connectivity
{
    [TestClass]
    public class UnitTest_WFProvisionFiberXboxGamePassVoucher : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFProvisionFiberXboxGamePassVoucher_OK()
        {
            var request = new ProvisionFiberXboxGamePassVoucherRequest
            {
                VoucherId = 0,
                ProcessingJobId = 0,
                Mode = ProvisionFiberXboxGamePassVoucherRequest.ProvisioningMode.Initial
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFProvisionFiberXboxGamePassVoucher(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}