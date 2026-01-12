using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_FiberMaintenance : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFProcessFiberMessageQueueRetries()
        {
            // Instantiate workflow
            var parameter = new ProcessFiberMessageQueueRetriesParameter
            {
                MessageIds = new List<int> { 23633950, 23633948, 23633944, 23633944, 23633944, 23633944, 23633490, 23154874 },
                EnqueueAsyncRetries = false
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(parameter, "Aruba", "admin-infrastructure@aruba.it");
            var workflow = new WFProcessFiberMessageQueueRetries(messageBrokerRequest);

            workflow.OnExecuteWorkflow = MockOnExecuteWorkflow;

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFForceFiberMessageQueueRetry()
        {
            // Instantiate workflow
            var parameter = new ForceFiberMessageQueueRetryRequest
            {
                MessageId = 24030968
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(parameter, "Aruba", "admin-infrastructure@aruba.it");
            var workflow = new WFForceFiberMessageQueueRetry(messageBrokerRequest);

            workflow.OnExecuteWorkflow = MockOnExecuteWorkflow;

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}