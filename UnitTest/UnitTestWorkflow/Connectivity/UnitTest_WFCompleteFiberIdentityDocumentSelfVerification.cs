using Aruba;
using Aruba.Business.DTO;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow.Connectivity
{
    [TestClass]
    public class UnitTest_WFCompleteFiberIdentityDocumentSelfVerification : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFCompleteFiberIdentityDocumentSelfVerification_OK()
        {
            var request = new FiberIdentityDocumentSelfVerificationCompletionRequest
            {
                SessionId = "SessId-0-6546-4ebf-9df6-79382ece900e",
                VerificationId = "VeriId-0-6546-4ebf-9df6-79382ece900e",
                VerificationCode = new SecureString("123456")
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request, userName: "xxx@aruba.it");
            var workflow = new WFCompleteFiberIdentityDocumentSelfVerification(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
