using Aruba.Business.DTO;
using Aruba.Workflow.Sms;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFSmsSyncTrendoo : UnitTest_Workflow_Base
    {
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

        [TestMethod]
        public void Test_WFSmsCheckAdminTrendoo()
        {
            var messageBrokerRequest = GetMessageBrokerRequest(true);
            var workflow = new WFSmsCheckAdminTrendoo(messageBrokerRequest);
            workflow.OnExecuteWorkflow = base.MockOnExecuteWorkflow;
            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_WFUpdateSmsMobytSubAccountId()
        {
            var messageBrokerRequest = GetMessageBrokerRequest(true);
            var workflow = new WFUpdateSmsMobytSubAccountId(messageBrokerRequest);
            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_WFEditTrendooAfterSubentro()
        {
            var paramenter = new SmsMobytUpdateTrendooSubentro { IdSmsMobyt = 51257 };
            var messageBrokerRequest = GetMessageBrokerRequest(paramenter);
            var workflow = new WFEditTrendooAfterSubentro(messageBrokerRequest);
            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());

        }
    }
}