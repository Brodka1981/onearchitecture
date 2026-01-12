using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_Connectivity_OFProvisioning_Migration_Workflow : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFStartIncomingFiberMigration_OK()
        {
            // Instantiate workflow
            var request = new StartIncomingFiberMigrationRequest
            {
                ActivationOrderId = 89667884,
                Operator = "WF_UTUser"
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFStartIncomingFiberMigration(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFResolveOutgoingFiberMigrationSessionCodeCheck_OK()
        {
            // Instantiate workflow
            var request = new ResolveOutgoingFiberMigrationSessionCodeCheckRequest
            {
                MigrationId = 123456,
                Result = true,
                Operator = "WF_UTUser"
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFResolveOutgoingFiberMigrationSessionCodeCheck(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFResolveOutgoingFiberMigrationManagementCheck_OK()
        {
            // Instantiate workflow
            var request = new ResolveOutgoingFiberMigrationManagementCheckRequest
            {
                MigrationId = 123456,
                Result = true,
                Operator = "WF_UTUser"
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFResolveOutgoingFiberMigrationManagementCheck(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFCancelIncomingFiberMigration_OK()
        {
            // Instantiate workflow
            var request = new CancelIncomingFiberMigrationRequest
            {
                MigrationId = 123456,
                Operator = "WF_UTUser"
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFCancelIncomingFiberMigration(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}