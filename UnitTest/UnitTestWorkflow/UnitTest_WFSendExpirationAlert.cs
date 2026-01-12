using Aruba.Business.DTO;
using Aruba.Workflow.Sms;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFSendExpirationAlert : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFSendExpirationAlert_OK()
        {
            //var messageBrokerRequest = GetMessageBrokerRequest(true);

            //            var workflow = new WFSendExpirationAlert(messageBrokerRequest);



            var intervals = new List<SendExpirationAlertInterval>();
            //intervals.Add(new SendExpirationAlertInterval() { Days = null, Months = 6 });
            intervals.Add(new SendExpirationAlertInterval() { Days = 9, Months = null });
            var parameter = new SendExpirationAlertParameter() { Intervals = intervals.ToArray() };

            var messageBrokerRequest = GetMessageBrokerRequest(parameter);
            //var workflow = new WFSendExpirationAlert(messageBrokerRequest);
            var workflow = new WFSendExpirationAlertInternal(messageBrokerRequest);

            workflow.Run();

            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}