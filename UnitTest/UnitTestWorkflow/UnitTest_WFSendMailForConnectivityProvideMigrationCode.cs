using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Workflow.ArubaWF.WFPayment;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFSendMailForConnectivityProvideMigrationCode : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void UnitTest_SendMigrationCode_Ok()
        {
            var request = new SendMailForConnectivityProvideMigrationCodeRequest
            {               
                ServiceId = 2211753,
                Login = "10766584@aruba.it",
                AddressIp = "127.0.0.1"                
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);

            var workflow = new WFSendMailForConnectivityProvideMigrationCode(messageBrokerRequest);

            workflow.Run();

            Assert.IsTrue(workflow.IsSuccess, "Workflow success");
        }

        
    }
}