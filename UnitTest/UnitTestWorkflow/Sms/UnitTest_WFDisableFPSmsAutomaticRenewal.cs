using System;
using System.Text;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Aruba.Business.DTO;
using Aruba.Workflow.Sms;
using Aruba.Utils;
using Aruba;

namespace UnitTestWorkflow.Sms
{
    [TestClass]
    public class UnitTest_WFDisableFPSmsAutomaticRenewal : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void TestMethod1()
        {
            var messageBrokerRequest = GetMessageBrokerRequest(new SmsDisableAutoRenew());
            string s = JsonSerializer.ObjectToString(messageBrokerRequest);
            var workflow = new WFDisableFPSmsAutomaticRenewal(messageBrokerRequest);

            workflow.Run();

            var result = workflow.Result;
        }
    }
}
