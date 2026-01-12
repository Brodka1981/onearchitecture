using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Workflow.Connectivity.EmptyIntervention;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_Connectivity_WF_IAV : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFUnitTest_CreatePin_OK()
        {
            var parameters = new FiberServiceEmptyInterventionCreatePinRequest
            {
                IsAuthorized = true,
                OperatorName = "test",
                OperatorReason = "test reason",
                ServiceId = 2157830
            };

            var messageBrokerRequest = GetMessageBrokerRequest(parameters);

            var workflow = new WFCreatePin(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_WFUnitTest_UpdatePin_OK()
        {
            var parameters = new FiberServiceEmptyInterventionUpdatePinRequest
            {
                Id = 1,
                Status = FiberServiceEmptyInterventionPinStatuses.Disputed
            };

            var messageBrokerRequest = GetMessageBrokerRequest(parameters);

            var workflow = new WFUpdatePin(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
        
        [TestMethod]
        public void Test_WFUnitTest_CreateOrders_OK()
        {
            var parameters = new FiberServiceEmptyInterventionCreateOrdersParameters
            {
            };

            var messageBrokerRequest = GetMessageBrokerRequest(parameters);

            var workflow = new WFCreateOrders(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
