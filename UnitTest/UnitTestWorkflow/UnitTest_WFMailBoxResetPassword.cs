using System;
using Aruba.MessageBrokerSystem.Entities;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Workflow.ArubaWF.WFSales;
using System.Collections.Generic;
using Aruba.Workflow.ArubaWF.WFResetPassword;
using System.Text.RegularExpressions;
using System.Security;
using System.Web;
using Aruba.Business.DTO;
using Aruba.Workflow.ArubaWF.WFCustomer;

namespace UnitTestWorkflow
{   
    [TestClass]
    public class UnitTest_WFMailBoxResetPassword : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFMailBoxResetPassword_OK()
        {
            var mailBoxNewPasswordRequest = new MailBoxNewPasswordRequest();
            //  token di task 106
            //mailBoxNewPasswordRequest.Token = "4Lj9r92b6FI3XlhZf8eYbhhSBbegdBpMjqCtlC0YLoeqaEnlLJe+UARbBH4B7468qkAmK8YvUstaG6I/R1sHgg==";
            mailBoxNewPasswordRequest.Token = "4Lj9r92b6FKW2Q7ziUKAw9HOqUM7ST+s6M8uqVOcdLDzGEEzervFqkmEkLpTxsAddmu0gJOv25XQP7L3+wTjFQ==";
            
            mailBoxNewPasswordRequest.MailBoxName = "test.one@aruba.it";
            mailBoxNewPasswordRequest.NewPassword = new Aruba.SecureString("aruba1234");

            var messageBrokerRequest = GetMessageBrokerRequest(mailBoxNewPasswordRequest);
            var workflow = new WFMailBoxResetPassword(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        //private static string GeneratePassword()
        //{
        //    var rnd = new Random();
        //    string newPassword = string.Empty;
        //    while (true)
        //    {

        //        // genera una password casuale lunga 10
        //        string tempPassword = System.Web.Security.Membership.GeneratePassword(10, 0).ToLower();

        //        // Sostituisce tutti i caratteri non alfanumerici con un numero
        //        tempPassword = Regex.Replace(tempPassword, @"[^a-z0-9]", m => rnd.Next(0, 9).ToString());

        //        // controlla che la password contenga numeri e lettere
        //        int letterCounter = Regex.Matches(tempPassword, @"[a-z]").Count;
        //        int numberCounter = Regex.Matches(tempPassword, @"[0-9]").Count;
        //        if ((letterCounter > 0) && (numberCounter > 0))
        //        {
        //            newPassword = tempPassword;
        //            return newPassword;
        //        }
        //    }
        //}
    }
}
