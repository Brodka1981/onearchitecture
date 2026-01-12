using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DTO = Aruba.Business.DTO;
using System.Collections.Generic;
using Aruba.Workflow.ESecurity;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_Esecurity_WFPaymentReminder : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFPaymentReminderSPID_OK()
        {
            var Intervals = new List<int>();
            //Intervals.Add(4);
            Intervals.Add(8);

            var par = new DTO.ESecurity.PaymentReminderSetUp
            {
                PaymentReminders = null,
                ProductCategoryCode = "SPID",
                ReminderType = DTO.ESecurity.OrderType.RenewOrder,
                SendIntervals = Intervals
                
            };

            var messageBrokerRequest = GetMessageBrokerRequest(par, "ARUBA", "admin-cart@aruba.it");

            var workflow = new WFPaymentReminder(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
