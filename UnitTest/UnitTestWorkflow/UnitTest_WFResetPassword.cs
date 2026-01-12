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

namespace UnitTestWorkflow
{   
    [TestClass]
    public class UnitTest_WFResetPassword : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFResetPassword()
        {           

            DTO.PasswordResetDetailsSecure objPwd = new DTO.PasswordResetDetailsSecure();
            objPwd.NewPassword = "56789aruba";//"giorgio666";// GeneratePassword();//"reset12345";
            objPwd.RequestToken = "578a28c7-0c89-478b-a788-73077b3dabe3";//"f2f99c8e-a8e6-437a-96c0-1bacec51fa65";
            
            var messageBrokerRequest = GetMessageBrokerRequest(objPwd);
            var workflow = new WFResetPassword(messageBrokerRequest);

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
