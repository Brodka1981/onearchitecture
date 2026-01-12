using Aruba;
using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace UnitTestWorkflow.Connectivity
{
    [TestClass]
    public class UnitTest_WFRequestFiberIdentityDocumentSelfVerification : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFRequestFiberIdentityDocumentSelfVerification_OK()
        {
            var request = new FiberIdentityDocumentSelfVerificationRequest
            {
                SessionId = "SessId-0-6546-4ebf-9df6-79382ece900e",
                DocumentType = FiberServiceIdentityDocumentType.IdentityCard,
                DocumentNumber = new SecureString("AZ1234567"),
                IssueDate = new SecureString(DateTime.Today.AddYears(-5).ToString("yyyy-MM-dd")),
                ExpirationDate = new SecureString(DateTime.Today.AddYears(5).ToString("yyyy-MM-dd")),
                FirstName = new SecureString("John"),
                LastName = new SecureString("Smith"),
                PhoneNumber = new SecureString("+48500000000")
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request, userName: "xxx@aruba.it");
            var workflow = new WFRequestFiberIdentityDocumentSelfVerification(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
