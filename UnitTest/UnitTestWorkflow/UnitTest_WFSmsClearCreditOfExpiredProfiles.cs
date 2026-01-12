using Aruba.Workflow.Sms;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFSmsClearCreditOfExpiredProfiles : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFSmsClearCreditOfExpiredProfiles()
        {
            var messageBrokerRequest = GetMessageBrokerRequest(true);
            var workflow = new WFSmsClearCreditOfExpiredProfiles(messageBrokerRequest);

            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}