using Aruba.Business.DTO;
using Aruba.Workflow.Connectivity.Metrics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow.Sla
{
    [TestClass]
    public class UnitTest_OPFiberServiceProcessMetrics : UnitTest_Workflow_Base
    {
        public UnitTest_OPFiberServiceProcessMetrics()
        {
        }

        [TestMethod]
        public void WFFiberServiceProcessMetrics_Run()
        {
            var request = new FiberServiceProcessMetricsParameters();

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFFiberServiceProcessMetrics(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
