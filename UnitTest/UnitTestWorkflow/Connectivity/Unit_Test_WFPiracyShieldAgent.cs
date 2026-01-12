using Aruba.Business.DTO;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow.Connectivity
{
    [TestClass]
    public class Unit_Test_WFPiracyShieldAgent : UnitTest_Workflow_Base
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

        [TestMethod]
        public void WFPiracyShieldAgentProcessItems_OK()
        {
            string values = "spiral.new-kool.com,stream.lc,aaaaa.com,truly.icu";

            var request = new PiracyShieldAgentProcessItemsRequest()
            {
                ProcessingStatus = Aruba.Business.ReadModel.Enums.PiracyShieldAgentProcessingStatuses.Processed,
                Values = values
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFPiracyShieldAgentProcessItems(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFPiracyShieldAgentAutoRevokeBlock_OK()
        {
            var request = new PiracyShieldAgentAutoRevokeBlockParameter();

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFPiracyShieldAgentAutoRevokeBlock(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFPiracyShieldAgentAutoProcess_OK()
        {
            var request = new PiracyShieldAgentAutoProcessParameter();

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFPiracyShieldAgentAutoProcess(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
