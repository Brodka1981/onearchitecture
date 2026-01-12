using Aruba.Workflow.Cloud;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTestWorkflow.Cloud
{
    [TestClass]
    public class UnitTest_WFPleskAutomations : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void TestController()
        {
            var messageBrokerRequest = GetMessageBrokerRequest(0); 

            var workflow = new WFCloudPleskAutomationController(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void TestEnqueuer()
        {
            var messageBrokerRequest = GetMessageBrokerRequest(0);

            var workflow = new WFCloudPleskAutomationEnqueuer(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
