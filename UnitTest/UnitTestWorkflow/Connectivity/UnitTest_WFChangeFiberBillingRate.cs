using Aruba.Business.DTO;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFChangeFiberBillingRate : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFChangeFiberBillingRate_Simulation_OK()
        {
            var request = new ChangeFiberBillingRateRequest
            {
                ServiceId = 123456,
                IsSimulated = true
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFChangeFiberBillingRate(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_WFChangeFiberBillingRate_OK()
        {
            var request = new ChangeFiberBillingRateRequest
            {
                ServiceId = 123456,
                IsSimulated = false,
                BillingRateCode = "STANDARD",
                Operator = "operator_UT"
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFChangeFiberBillingRate(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
