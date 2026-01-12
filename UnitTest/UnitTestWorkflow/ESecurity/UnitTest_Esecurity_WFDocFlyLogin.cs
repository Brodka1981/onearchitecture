using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DTO = Aruba.Business.DTO;
using System.Collections.Generic;
using Aruba.Workflow.ESecurity;
using Aruba.Workflow.ESecurity.DocFly;

namespace UnitTestWorkflow.ESecurity
{
    [TestClass]
    public class UnitTest_Esecurity_WFDocFlyLogin: UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFDocFlyLogin_OK()
        {
            var Intervals = new List<int>();
            //Intervals.Add(4);
            Intervals.Add(32);

            //var par = new DTO.ESecurity.DocFlyLoginRequest
            //{
            //    Username = "utente_carrello_4",
            //    Password = "Aruba123!"
            //};

            var par = new DTO.ESecurity.SecureDocFlyLoginRequest() { Username = "utente_carrello_4", Password = new Aruba.SecureString("Aruba123!") };


            var messageBrokerRequest = GetMessageBrokerRequest(par, "ARUBA", "admin-cart@aruba.it");


            var workflow = new WFDocFlyLogin(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
