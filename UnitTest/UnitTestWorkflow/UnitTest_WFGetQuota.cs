using System.Collections.Generic;
using Aruba;
using Aruba.Business.DTO;
using Aruba.Workflow.ESecurity.DocFly;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UnitTest.Common;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFGetQuota : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void TestWFGetQuota()
        {
            var username = MockupFactory.GetFakeUsernameRequest();
            var messageBrokerRequest = GetMessageBrokerRequest(username);

            var x = JsonSerializer.ObjectToString(messageBrokerRequest);

            var workflow = new WFGetQuota(messageBrokerRequest);
            workflow.Run();

            QuotaResponse workflowResult = workflow.Result;

            Assert.IsTrue(workflow.IsSuccess);
        }
    }
}
