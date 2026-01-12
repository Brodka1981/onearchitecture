using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFChangeFiberType : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFChangeFiberType_Simulation_OK()
        {
            var request = new ChangeFiberTypeRequest
            {
                ServiceId = 123456,
                IsSimulated = true
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFChangeFiberType(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_WFChangeFiberType_OK()
        {
            var request = new ChangeFiberTypeRequest
            {
                ServiceId = 123456,
                DestinationType = FiberServiceType.Pro,
                IsSimulated = false,
                Operator = "unit.test",
                Note = "Some note."
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFChangeFiberType(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}