using Aruba.Business.DTO;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFChangeFiberOffer : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFChangeFiberOffer_Simulation_OK()
        {
            var request = new ChangeFiberOfferRequest
            {
                ServiceId = 123456,
                IsSimulated = true
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFChangeFiberOffer(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_WFChangeFiberOffer_OK()
        {
            var request = new ChangeFiberOfferRequest
            {
                ServiceId = 123456,
                DiscountCodes = new List<string> { "AAA" },
                PriceListCode = "CONNECTIVITY_22B",
                IsSimulated = false,
                Operator = "operator_UT"
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFChangeFiberOffer(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}