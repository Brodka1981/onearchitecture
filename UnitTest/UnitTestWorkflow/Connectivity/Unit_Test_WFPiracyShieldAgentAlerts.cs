using Aruba.Business.DTO;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow.Connectivity
{
    [TestClass]
    public class Unit_Test_WFPiracyShieldAgentAlerts : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFPiracyShieldAgentAlerts_OK()
        {
            var request = new PiracyShieldAgentAlertsParameter();

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFPiracyShieldAgentAlerts(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
