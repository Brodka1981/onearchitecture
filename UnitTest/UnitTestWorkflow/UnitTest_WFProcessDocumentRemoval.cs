using Aruba.Business.DTO;
using Aruba.Workflow.ArubaWF.CustomerDocument;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFProcessDocumentRemoval : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFProcessDocumentRemoval_OK()
        {
            // Create parameter to pass to workflow
            ProcessDocumentRemovalRequest parameter = new ProcessDocumentRemovalRequest
            {
                DaysAfterDelete = 10
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(parameter, "Aruba", "10766666@aruba.it");

            // Instantiate workflow
            var workflow = new WFProcessDocumentRemoval(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}