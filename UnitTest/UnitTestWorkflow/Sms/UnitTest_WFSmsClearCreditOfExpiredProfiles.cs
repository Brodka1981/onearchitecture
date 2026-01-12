using System;
using System.Text;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Aruba.Business.DTO;
using Aruba.Workflow.Sms;

namespace UnitTestWorkflow.Sms
{
    /// <summary>
    /// Summary description for UnitTest_WFSmsClearCreditOfExpiredProfiles
    /// </summary>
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


        [TestMethod]
        public void Test_WFSmsSyncTrendoo()
        {
            var messageBrokerRequest = GetMessageBrokerRequest(true);
            var workflow = new WFSmsSyncTrendoo(messageBrokerRequest);

            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
