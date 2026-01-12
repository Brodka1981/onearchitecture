using Aruba.Business.DTO;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFProcessFiberMiseFinalizations : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFProcessFiberMiseFinalizations_OK()
        {
            var parameters = new ProcessFiberMiseFinalizationsParameter
            {
                ServiceId = 2215667,
                //CustomerDocumentId = 466
            };

            var messageBrokerRequest = GetMessageBrokerRequest(parameters);
            var workflow = new WFProcessFiberMiseFinalizations(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}