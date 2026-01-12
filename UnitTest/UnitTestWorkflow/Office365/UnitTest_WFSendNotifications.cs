using Aruba.Business.DTO;
using Aruba.Workflow.ArubaWF.WFNotification;
using Aruba.Workflow.Office365.Schedulers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow.Office365
{
    [TestClass]
    public class UnitTest_WFSendNotifications : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFSendDnsConfigurationOffice365Email_OK()
        {
            var request = new SendDnsConfigurationOffice365Email()
            {
                ServiceID = 2222,
            };
            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(request);

            // Instantiate workflow 
            var workflow = new WFSendDnsConfigurationOffice365Email(messageBrokerRequest);
            workflow.OnExecuteWorkflow = base.MockOnExecuteWorkflow;
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFSendActivatingErrorOffice365Email_OK()
        {
            var request = new SendActivatingErrorOffice365Email()
            {
                ServiceID = 2222,
            };
            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(request);

            // Instantiate workflow 
            var workflow = new WFSendActivatingErrorOffice365Email(messageBrokerRequest);
            workflow.OnExecuteWorkflow = base.MockOnExecuteWorkflow;
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFSendUpgradedOffice365Email_OK()
        {
            var request = new SendUpgradedOffice365EmailInfo()
            {
                ServiceID = 2222,
                OrderID = 53788386
            };
            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(request);

            // Instantiate workflow 
            var workflow = new WFSendUpgradedOffice365Email(messageBrokerRequest);
            workflow.OnExecuteWorkflow = base.MockOnExecuteWorkflow;
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFSendReactivatedOffice365Email_OK()
        {
            var request = new SendReactivatedOffice365EmailInfo()
            {
                ServiceID = 2222,
                OrderID = 53788386
            };
            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(request);

            // Instantiate workflow 
            var workflow = new WFSendReactivatedOffice365Email(messageBrokerRequest);
            workflow.OnExecuteWorkflow = base.MockOnExecuteWorkflow;
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFSendDnsConfigurationReminderOffice365Email_OK()
        {
            var request = new SendDnsConfigurationOffice365EmailReminder()
            {
                DaysFromLastModified = -4
            };
            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(request);

            // Instantiate workflow 
            
            var workflow = new WFSendDnsConfigurationReminderOffice365Email(messageBrokerRequest);
            workflow.OnExecuteWorkflow = base.MockOnExecuteWorkflow;
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFSendSuspendedOffice365Email_OK()
        {
            var request = new SendSuspendedOffice365EmailInfo()
            {
                ServiceID = 2222
            };
            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(request);

            // Instantiate workflow 
            var workflow = new WFSendSuspendedOffice365Email(messageBrokerRequest);
            workflow.OnExecuteWorkflow = base.MockOnExecuteWorkflow;
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }        
    }
}
