using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_FiberReminders : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFProcessFiberDocumentUploadReminders_OK()
        {
            // Instantiate workflow
            var parameter = new ProcessFiberDocumentUploadRemindersParameter
            {
                Reminders = new List<ProcessFiberDocumentUploadRemindersReminderConfiguration>
                {
                    new ProcessFiberDocumentUploadRemindersReminderConfiguration
                    {
                        ReminderCode = "DocumentUpload_Pay+3",
                        MinDaysAfterPayment = 3,
                        MaxDaysAfterPayment = 5
                    },
                    new ProcessFiberDocumentUploadRemindersReminderConfiguration
                    {
                        ReminderCode = "DocumentUpload_Pay+5",
                        MinDaysAfterPayment = 5,
                        MaxDaysAfterPayment = 10
                    },
                    new ProcessFiberDocumentUploadRemindersReminderConfiguration
                    {
                        ReminderCode = "DocumentUpload_Pay+10",
                        MinDaysAfterPayment = 10,
                        MaxDaysAfterPayment = 65
                    },
                    new ProcessFiberDocumentUploadRemindersReminderConfiguration
                    {
                        ReminderCode = "DocumentUpload_Pay+65",
                        MinDaysAfterPayment = 65,
                        MaxDaysAfterPayment = null
                    }
                }
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(parameter, "Aruba", "admin-infrastructure@aruba.it");
            var workflow = new WFProcessFiberDocumentUploadReminders(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFProcessFiberActivationInProgressReminders_OK()
        {
            // Instantiate workflow
            var parameter = new ProcessFiberActivationInProgressRemindersParameter
            {
                Reminders = new List<ProcessFiberActivationInProgressRemindersReminderConfiguration>
                {
                    new ProcessFiberActivationInProgressRemindersReminderConfiguration
                    {
                        ReminderCode = "ActivationInProgress_Start+5",
                        MinDaysAfterRequestSending = 5,
                        MaxDaysAfterRequestSending = 10
                    }
                }
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(parameter, "Aruba", "admin-infrastructure@aruba.it");
            var workflow = new WFProcessFiberActivationInProgressReminders(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFProcessFiberFirstOrderPaymentReminders_OK()
        {
            // Instantiate workflow
            var parameter = new ProcessFiberFirstOrderPaymentRemindersParameter
            {
                Reminders = new List<ProcessFiberFirstOrderPaymentRemindersReminderConfiguration>
                {
                    new ProcessFiberFirstOrderPaymentRemindersReminderConfiguration
                    {
                        ReminderCode = "FirstOrderPayment_Create+3",
                        MinDaysAfterCreation = 3,
                        MaxDaysAfterCreation = 5
                    },
                    new ProcessFiberFirstOrderPaymentRemindersReminderConfiguration
                    {
                        ReminderCode = "FirstOrderPayment_Create+5",
                        MinDaysAfterCreation = 5,
                        MaxDaysAfterCreation = 10
                    },
                    new ProcessFiberFirstOrderPaymentRemindersReminderConfiguration
                    {
                        ReminderCode = "FirstOrderPayment_Create+10",
                        MinDaysAfterCreation = 10,
                        MaxDaysAfterCreation = 80
                    }
                }
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(parameter, "Aruba", "admin-infrastructure@aruba.it");
            var workflow = new WFProcessFiberFirstOrderPaymentReminders(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFProcessFiberSddPaymentFailNotification_OK()
        {
            // Instantiate workflow
            var parameter = new ProcessFiberSddPaymentFailNotificationParameter
            {
                MinDaysAfterPaymentEnqueue = 5,
                MaxDaysAfterPaymentEnqueue = 10
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(parameter, "Aruba", "admin-infrastructure@aruba.it");
            var workflow = new WFProcessFiberSddPaymentFailNotification(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFProcessFiberMiseRequestExpirationReminders_OK()
        {
            // Instantiate workflow
            var parameter = new ProcessFiberMiseRequestExpirationRemindersParameter
            {
                Reminders = new List<ProcessFiberMiseRequestExpirationRemindersReminderConfiguration>
                {
                    new ProcessFiberMiseRequestExpirationRemindersReminderConfiguration
                    {
                        ReminderCode = "MiseRequestExpiration",
                        MinDaysFromVoucherRequest = 75,
                        MaxDaysFromVoucherRequest = 90
                    }
                }
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(parameter, "Aruba", "admin-infrastructure@aruba.it");
            var workflow = new WFProcessFiberMiseRequestExpirationReminders(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

    }
}