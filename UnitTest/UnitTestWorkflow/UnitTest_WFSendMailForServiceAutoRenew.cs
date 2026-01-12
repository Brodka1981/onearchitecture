using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    /// <summary>
    /// Summary description for UnitTest_WFPutSmsAutomaticRenewal
    /// </summary>
    [TestClass]
    public class UnitTest_WFSendMailForServiceAutoRenew : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_SendMailForPaymentModification()
        {
            var request = new SendMailForConnectivityAutomaticRenewalRequest()
            {
                ServiceId = 2211940,
                NotificationType = "RegMetodoPag",
                DeviceType = DeviceType.CreditCard
            };
            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFSendMailForConnectivityAutoRenew(messageBrokerRequest);

            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_SendMailForEnableAutomaticRenewal()
        {
            var request = new SendMailForConnectivityAutomaticRenewalRequest()
            {                
                ServiceId = 2211940,                
                NotificationType = "ModificaMetodoPag",
                DeviceType = DeviceType.PayPal
            };
            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFSendMailForConnectivityAutoRenew(messageBrokerRequest);

            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}