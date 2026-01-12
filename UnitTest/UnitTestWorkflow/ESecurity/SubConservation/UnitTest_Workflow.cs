using Aruba.Business.DTO;
using Aruba.Workflow.ESecurity.SubConservation;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace UnitTestWorkflow.ESecurity.SubConservation
{
    [TestClass]
    public class UnitTest_Workflow : UnitTest_Workflow_Base
    {
        public static string DefaultLoginWeb = "admin-esecurity@aruba.it";
        public static string DefaultCompanyCodeName = "ARUBA";

        public UnitTest_Workflow() { }

        [TestMethod]
        public void Test_WFAutoRenewRepricingReminder()
        {
            var messageBrokerRequest = GetMessageBrokerRequest(new AutoRenewRepricingReminderSetup()
            {
                DayReminder = 37,
                RepriceDate = new System.DateTime(2024,11,11),
                TemplateMail = "AutoRenew-Repricing-37",
                Language = "it",
                ServiceStatues = new List<int>() {
                    2, // Active
                },
            },
            DefaultCompanyCodeName,
            DefaultLoginWeb);
            var workflow = new WFAutoRenewRepricingReminder(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsFalse(workflow.IsSuccess);
        }

    }
}
