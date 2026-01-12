using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.FastwebBulkProvisioning;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow.FWBulkProvisioning
{
    [TestClass]
    public class WFBulkProvisioningTest : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFBulkProvisioningSyncSftp_OK()
        {
            // Instantiate workflow
            var request = new FWBulkProvisioningSyncSftpParameters();

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFBulkProvisioningSyncSftp(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFBulkProvisioningImportOrders_OK()
        {
            // Instantiate workflow
            var request = new FWBulkProvisioningImportOrdersParameters();

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFBulkProvisioningImportOrders(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFBulkProvisioningExportOrders_OK()
        {
            // Instantiate workflow
            var request = new FWBulkProvisioningExportOrdersParameters();

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFBulkProvisioningExportOrders(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFBulkProvisioningArchiveOrders_OK()
        {
            // Instantiate workflow
            var request = new FWBulkProvisioningArchiveOrdersParameters();

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFBulkProvisioningArchiveOrders(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
