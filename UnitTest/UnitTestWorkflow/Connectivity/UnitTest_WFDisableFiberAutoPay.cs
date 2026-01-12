using Aruba.Business.DTO;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow.Connectivity
{
    [TestClass]
    public class UnitTest_WFDisableFiberAutoPay : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFDisableFiberAutoPay_OK()
        {
            var request = new DisableFiberAutoPayRequest
            {
                ServiceId = 123456,
                IsRevoked = false,
                Operator = "marek.poczatek"
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFDisableFiberAutoPay(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
