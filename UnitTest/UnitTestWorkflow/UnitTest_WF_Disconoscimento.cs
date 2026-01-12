using Aruba.Business.DTO;
using Aruba.Interfaces.Model;
using Aruba.ServiceReferences;
using Aruba.Workflow.ArubaWF.WFCustomer;
using Aruba.Workflow.Sms;

using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WF_Disconoscimento : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFSendDisconoscimentoNotification()
        {
            var request = new SendDisconoscimentoNotificationRequest() {
                GuidChange = new System.Guid("2F1AEE16-8BBA-4058-9EDC-907418DB3A88")
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(request);

            // Instantiate workflow 
            var workflow = new WFSendDisconoscimentoNotification(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void WFRestoreDataDisconoscimento()
        {
            

            var request = new RestoreDataDisconoscimentoRequest()
            {
                GuidChange = new System.Guid("84f3eded-93fe-4c74-8a30-06fdbc63bf81"),
                RequestApp = "UserDataChangeRejectionApp",
                RequestDevice = "TEST DEVICE"
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(request);

            // Instantiate workflow 
            var workflow = new WFRestoreDataDisconoscimento(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        //[TestMethod]
        //public void InvalidateAllUserSessionWithKafka()
        //{
        //    try
        //    {
        //        var custModelInterface = new CUST_ModelInterface(null);
        //        custModelInterface.InvalidateAllUserSessionKeyCloak("10766744@aruba.it");
        //    }catch(Exception ex)
        //    {
        //        Console.Write(ex.Message);
        //    }
            
        //}

        [TestMethod]
        public void SendResetPasswordLinkMail()
        {
            var serviceManager = new ServiceManager();
            var loginService = serviceManager.GetLoginService();
            var resultSendResetMailPassword = loginService.SendResetPasswordLinkMail(new Aruba.ServiceReferences.LoginService.SendResetPasswordLinkMailRequest()
            {
                CustomerEmail = "m.pagliarani@fastcode.it",
                CustomerId = 10843189,
                GetResetPasswordLinkRequest = new Aruba.ServiceReferences.LoginService.GetResetPasswordLinkRequest()
                {
                    //Pin = null,
                    //ServiceID = 0,
                    //ServiceTypeID = 0,
                    RedirectUrl = "",
                    ServiceCode = "ARUBA",
                    CompanyID = 1,
                    Login = "10766744@aruba.it",
                    Lang = "it",
                    //IPRequest = "10.255.130.245",
                    IPRequest = "127.0.0.1",
                    IsSetPassword = false
                }
            });

        }
    }
}