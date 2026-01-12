using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_Connectivity_OFProvisioning_Deactivation_Workflow : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFStartFiberDeactivation_OK()
        {
            // Instantiate workflow
            var request = new StartFiberDeactivationRequest
            {
                ServiceId = 2210959,
                Operator = "xxx"
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFStartFiberDeactivation(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
        [TestMethod]
        public void WFProcessRadiusProvisioningForStopGo_OK()
        {
            // Instantiate workflow
            var request = new RadiusProvisioningStopGoParameter
            {
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFProcessRadiusProvisioningForStopGo(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}