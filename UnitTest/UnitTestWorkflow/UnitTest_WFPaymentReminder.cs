using System.Collections.Generic;
using Aruba;
using Aruba.Business.DTO.ESecurity;
using Aruba.Workflow.ESecurity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UnitTest.Common;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFPaymentReminder : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void TestWFPaymentReminderSPIDOk()
        {
            var paymentReminders = MockupFactory.GetFakePaymentReminderSPIDSetUp();
            var messageBrokerRequest = GetMessageBrokerRequest(paymentReminders);

            var x = JsonSerializer.ObjectToString(messageBrokerRequest);

            var workflow = new WFPaymentReminder(messageBrokerRequest);
            workflow.Run();

            List<PaymentReminderMailResult> workflowResult = workflow.Result;

            Assert.IsTrue(workflow.IsSuccess);
        }

        [TestMethod]
        public void TestWFPaymentReminderSubConservationOk()
        {
            var paymentReminders = MockupFactory.GetFakePaymentReminderSubConservationSetUp();
            var messageBrokerRequest = GetMessageBrokerRequest(paymentReminders);

            //var x = JsonSerializer.ObjectToString(messageBrokerRequest);

            var workflow = new WFPaymentReminder(messageBrokerRequest);
            workflow.Run();

            List<PaymentReminderMailResult> workflowResult = workflow.Result;

            Assert.IsTrue(workflow.IsSuccess);
        }
    }
}
