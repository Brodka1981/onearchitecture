using Aruba.Business.DTO;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow.Connectivity
{
    [TestClass]
    public class UnitTest_WFCleanFiberIdentityDocumentSelfVerifications : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFCleanFiberIdentityDocumentSelfVerifications_OK()
        {
            var request = new CleanFiberIdentityDocumentSelfVerificationsParameter();

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFCleanFiberIdentityDocumentSelfVerifications(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
