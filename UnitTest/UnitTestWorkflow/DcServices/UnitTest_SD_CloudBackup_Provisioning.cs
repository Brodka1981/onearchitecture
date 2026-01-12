using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.DcServices.WFAutoRenewSD;
using Aruba.Workflow.ArubaWF.DcServices;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow.DedicatedServer
{
    [TestClass]
    public class UnitTest_SD_CloudBackup_Provisioning : UnitTest_Workflow_Base
    {

        [TestMethod]
        public void Test_WFDcServiceCloudBackupProvisioning_OK()
        {
            // Create parameter to pass to workflow
            var cs = new DcServiceCloudBackupProvisioningParameter()
            {
                NumMaxRecordsToProvisioning = 30,
                NumMaxRetryProvisioning = 30
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(cs);

            string serialized = Aruba.JsonSerializer.ObjectToString(messageBrokerRequest);

            // Instantiate workflow
            var workflow = new WFDcServiceCloudBackupProvisioning(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            //Assert.IsFalse(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        
    }

}