using System;
using System.Collections.Generic;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Cloud;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow.Cloud
{
    [TestClass]
    public class UnitTest_WfReactivateSuspendedOrdersCloud : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void TestMethod1()
        {
            var messageBrokerRequest = GetMessageBrokerRequest(new MessageBrokerRequest()
            {
                WorkflowParameters = new List<WorkflowDynamicParameter>()
            });

            // Instantiate workflow
            var workflow = new WfReactivateSuspendedOrdersCloud(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());

        }
    }
}
