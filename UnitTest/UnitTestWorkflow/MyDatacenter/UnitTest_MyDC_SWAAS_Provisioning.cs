using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Aruba.Workflow.ArubaWF.DcServices.MyDatacenter;

namespace UnitTestWorkflow.DedicatedServer.MyDatacenter
{
    [TestClass]
    public class UnitTest_MyDC_SWAAS_Provisioning : UnitTest_Workflow_Base
    {

        [TestMethod]
        public void Test_WFMyDatacenterSWAASProvisioning_OK()
        {
            // Create parameter to pass to workflow
            var cs = new MyDatacenterSWAASProvisioningParameter()
            {
                NumMaxRecordsToProvisioning = 30,
                NumMaxRetryProvisioning = 30
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(cs);

            string serialized = Aruba.JsonSerializer.ObjectToString(messageBrokerRequest);

            // Instantiate workflow
            var workflow = new WFMyDatacenterSWAASProvisioning(messageBrokerRequest);
                               

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }


        [TestMethod]
        public void Test_WFMyDatacenterSWAASDeprovisioning_OK()
        {
            // Create parameter to pass to workflow
            var cs = new MyDatacenterSWAASDeprovisioningParameter() {
                DaysFromExpirationToSwitchOFFLINE = 1,
                DaysFromOfflineToSwitchDELETION = 8
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(cs);

            string serialized = Aruba.JsonSerializer.ObjectToString(messageBrokerRequest);

            // Instantiate workflow
            var workflow = new WFMyDatacenterSWAASDeprovisioning(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }

}