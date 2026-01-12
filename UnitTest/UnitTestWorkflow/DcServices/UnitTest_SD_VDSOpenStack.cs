using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Aruba.Workflow.ArubaWF.DcServices.WFVDSOpenStack;

namespace UnitTestWorkflow.DedicatedServer
{
    [TestClass]
    public class UnitTest_SD_VDSOpenStack : UnitTest_Workflow_Base
    {

        [TestMethod]
        public void Test_WFVDSOpenStackProvisioning_OK()
        {
            // Create parameter to pass to workflow
            var cs = new VDSOpenStackProvisioningParameter()
            {
                NumMaxRecordsToProvisioning = 30,
                NumMaxRetryProvisioning = 30
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(cs);

            string serialized = Aruba.JsonSerializer.ObjectToString(messageBrokerRequest);

            // Instantiate workflow
            var workflow = new WFVDSOpenStackProvisioning(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_WFVDSOpenStackDeprovisioning_OK()
        {
            // Create parameter to pass to workflow
            var cs = new VDSOpenStackDeprovisioningParameter() {
                DaysFromExpirationToServerOFFLINE=1,
                DaysFromOfflineToServerDELETION=8
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(cs);

            string serialized = Aruba.JsonSerializer.ObjectToString(messageBrokerRequest);

            // Instantiate workflow
            var workflow = new WFVDSOpenStackDeprovisioning(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_WFVDSOpenStackCancelPassword_OK()
        {
            // Create parameter to pass to workflow
            var cs = new VDSOpenStackCancelPasswordParameter() {
                NumMaxRecordsToProvisioning = 30,
                NumMaxRetryProvisioning = 30
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(cs);

            string serialized = Aruba.JsonSerializer.ObjectToString(messageBrokerRequest);

            // Instantiate workflow
            var workflow = new WFVDSOpenStackCancelPassword(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }


        [TestMethod]
        public void Test_WFVDSOpenStackStartServer_OK()
        {
            // Create parameter to pass to workflow
            var cs = new VDSOpenStackStartServerParameter()
            {
                ServerId = 51330
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(cs);

            string serialized = Aruba.JsonSerializer.ObjectToString(messageBrokerRequest);

            // Instantiate workflow
            var workflow = new WFVDSOpenStackStartServer(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_WFVDSOpenStackStopServer_OK()
        {
            // Create parameter to pass to workflow
            var cs = new VDSOpenStackStopServerParameter()
            {
                ServerId = 1233213
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(cs);

            string serialized = Aruba.JsonSerializer.ObjectToString(messageBrokerRequest);

            // Instantiate workflow
            var workflow = new WFVDSOpenStackStopServer(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_WFVDSOpenStackPowerOffServer_OK()
        {
            // Create parameter to pass to workflow
            var cs = new VDSOpenStackPowerOffServerParameter()
            {
                ServerId = 1233213
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(cs);

            string serialized = Aruba.JsonSerializer.ObjectToString(messageBrokerRequest);

            // Instantiate workflow
            var workflow = new WFVDSOpenStackPowerOffServer(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}