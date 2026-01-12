using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.Workflow.ArubaWF.DcServices;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DTO = Aruba.Business.DTO;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WF_CloudBackup : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFDcServiceCloudBackupCheckAvailableSpace_OK()
        {
            var request = new DTO.DcServiceCloudBackupCheckAvailableSpaceParameter
            {
                
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(request);

            string serialized = Aruba.JsonSerializer.ObjectToString(messageBrokerRequest);

            // Instantiate workflow
            var workflow = new WFDcServiceCloudBackupCheckAvailableSpace(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFRestoreBackupAccount_OK()
        {
            var param = new DTO.RestoreBackupAccountParameter() { BackupAccountId = 1707 };
            

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(param);

            // Instantiate workflow 
            var workflow = new WFRestoreBackupAccount(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFGetBackupAccount_OK()
        {
            var cloudBackupService = ServiceManager.GetWsBackupService();
            var service = cloudBackupService.GetBackupAccount(1528);

        }
    }
}
