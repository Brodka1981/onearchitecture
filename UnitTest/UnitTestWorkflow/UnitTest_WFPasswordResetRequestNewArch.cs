using System;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFCustomer;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UnitTest.Common;
using DTO = Aruba.Business.DTO;
using Aruba.Workflow.ArubaWF.WFAuthentication;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFPasswordResetRequestNewArch : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFPasswordResetRequestNewArch_OK()
        {
            var messageBrokerRequest = GetMessageBrokerRequest(new DTO.PasswordResetRequestDetails
            {
                UserName = "gianni.mancini@aruba.it"
            });
            //messageBrokerRequest.CompanyID = 4;
            //messageBrokerRequest.ClientIP = "188.188.188.188";
            //messageBrokerRequest.Login = "gianni.mancini@aruba.it";
            var workflow = new WFPasswordResetRequestNewArch(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
