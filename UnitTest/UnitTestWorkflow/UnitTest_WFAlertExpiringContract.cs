using System;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFCustomer;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UnitTest.Common;
using DTO = Aruba.Business.DTO;
using Aruba.Workflow.ArubaWF.WFContract;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFAlertExpiringContract : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFAlertExpiringContract_OK()
        {
            //attenzione, queto test e' da eseguire per websolution.
            var messageBrokerRequest = GetMessageBrokerRequest(new DTO.AlertExpiringContract
            {
                CompanyCode = "WebSolutions",
                BrandCode = "WebSolutions",
                MaxMonthsBeforeExpiration = 2
            },DefaultCompanyCodeWebSol,DefaultLoginWebSol);
            //messageBrokerRequest.CompanyID = 4;
            //messageBrokerRequest.ClientIP = "188.188.188.188";
            //messageBrokerRequest.Login = "gianni.mancini@aruba.it";
            var workflow = new WFAlertExpiringContracts(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}