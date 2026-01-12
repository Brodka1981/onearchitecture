using System;
using System.Text;
using System.Collections.Generic;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFAuthentication;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace UnitTestWorkflow
{
    /// <summary>
    /// Summary description for UnitTest_WFPostChangePassword
    /// </summary>
    [TestClass]
    public class UnitTest_WFChangePassword
    {
        [TestMethod]
        public void WFChangePassword_OK()
        {
            var oldPassword = "123aruba";
            var newPassword = "newPassword";
            var customerID = 2761042;

            // Create parameter to pass to workflow
            var passwordResetDetails = new DTO.ChangePasswordDetails
            {
                CustomerID = customerID, 
                OldPassword = oldPassword, 
                NewPassword = newPassword
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(passwordResetDetails);

            messageBrokerRequest.ClientIP = "188.188.188.188";
            messageBrokerRequest.Login = "5217623@aruba.it";

            // Instantiate workflow 
            var workflow = new WFPostChangePasswordRequest(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());

            // Revert changes
            if (workflow.IsSuccess)
            {
                // Create parameter to pass to workflow
                passwordResetDetails = new DTO.ChangePasswordDetails
                {
                    CustomerID = customerID,
                    OldPassword = newPassword,
                    NewPassword = oldPassword
                };

                // Incapsulate parameter in MessageBrokerRequest
                messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(passwordResetDetails);

                messageBrokerRequest.ClientIP = "188.188.188.188";
                messageBrokerRequest.Login = "5217623@aruba.it";

                // Instantiate workflow 
                workflow = new WFPostChangePasswordRequest(messageBrokerRequest);

                // Run workflow
                workflow.Run();

                Assert.IsTrue(workflow.IsSuccess, "Workflow not success (revert cahnges): {0}", workflow.GetErrorDescription());
            }
        }
    }
}
