using Aruba.Business.DTO;
using Aruba.Workflow.Office365.Schedulers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace UnitTestWorkflow
{
    /// <summary>
    /// Summary description for UnitTest_WFCreateOffice365
    /// </summary>
    [TestClass]
    public class UnitTest_WFSendReminder : UnitTest_Workflow_Base
    { 
        [TestMethod]
        public void WFSendExpiringRefreshTokenReminder()
        {
            // Create parameter to pass to workflow
            var autorenewRequest = new SendReminderAutoRenewRequest();

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(autorenewRequest);

            // Instantiate workflow 
            var workflow = new WFSendExpiringRefreshTokenReminder(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFSendReminderAutoRenew_OK()
        {
            // Create parameter to pass to workflow
            var autorenewRequest = new SendReminderAutoRenewRequest();

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(autorenewRequest);

            // Instantiate workflow 
            var workflow = new WFSendReminderAutoRenew(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFSendExpiringReminder_OK()
        {
            // Create parameter to pass to workflow
            var sendExpiringReminderRequest = new SendExpiringReminderRequest()
            {
                NotificationConfiguration = new List<NotificationConfiguration>()
                {
                    new NotificationConfiguration() { DaysToExpiration = 15, NotificationTypeID = 109 },
                    new NotificationConfiguration() { DaysToExpiration = 7, NotificationTypeID = 110 },
                    new NotificationConfiguration() { DaysToExpiration = 2, NotificationTypeID = 111 }
                }
            };

            //var ser = Aruba.JsonSerializer.ObjectToString<SendExpiringReminderRequest>(sendExpiringReminderRequest);

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(sendExpiringReminderRequest);

            // Instantiate workflow 
            var workflow = new WFSendExpiringReminder(messageBrokerRequest);
            workflow.OnExecuteWorkflow = base.MockOnExecuteWorkflow;

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());            
        }

        [TestMethod]
        public void WFSendExpiredReminder_OK()
        {
            // Create parameter to pass to workflow
            var sendExpiredReminderRequest = new SendExpiredReminderRequest()
            {
                DaysToExpiration = new List<int>() { -20, -45 }
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(sendExpiredReminderRequest);

            // Instantiate workflow 
            var workflow = new WFSendExpiredReminder(messageBrokerRequest);
            workflow.OnExecuteWorkflow = base.MockOnExecuteWorkflow;

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFSendUnpaidOrderReminder_OK()
        {
            // Create parameter to pass to workflow
            var sendUnpaidOrderReminderRequest = new SendUnpaidOrderReminderRequest()
            {
                SendFrequencyDays = 7,
                StartDaysFromOrder = 7,
                EndDaysFromOrder = 90
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(sendUnpaidOrderReminderRequest);

            // Instantiate workflow 
            var workflow = new WFSendUnpaidOrderReminder(messageBrokerRequest);
            workflow.OnExecuteWorkflow = base.MockOnExecuteWorkflow;

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
