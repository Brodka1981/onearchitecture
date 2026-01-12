using System;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFAuthentication;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFPasswordResetRequest: UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFPasswordResetRequest_OK()
        {
            // Create parameter to pass to workflow
            var passwordResetDetails = new DTO.PasswordResetDetailsOldArch { CustomerID = 4340651 };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(passwordResetDetails);

            //messageBrokerRequest.Login = "5217624@aruba.it";
            //messageBrokerRequest.ClientIP = "188.188.188.188";

            // Instantiate workflow 
            var workflow = new WFPasswordResetRequest(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
