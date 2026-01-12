using System;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Cloud;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow.Cloud.Abuse
{
    [TestClass]
    public class UnitTest_WfMonthlyReports
    {
        [TestMethod]
        public void TestMethod1()
        {

            var workflow = new WFAbuseCloudMonthlyReports(new MessageBrokerRequest());

            workflow.Run();

            Assert.IsTrue(workflow.IsSuccess, workflow.GetErrorDescription());

        }
    }
}
