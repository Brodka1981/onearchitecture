using System;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFCustomer;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using UnitTest.Common;
using DTO = Aruba.Business.DTO;
using Aruba.Workflow.ArubaWF.WFOrder;
using Aruba;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFOrderPaymentRemind : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFOrderPaymentRemind_OK()
        {
            var par = new DTO.OrderPaymentRemind
            {
                CompanyCode = "9NET",
                BrandCode = "WebSolutions",
                DayPeriod = 2
            };

            var messageBrokerRequest = GetMessageBrokerRequest(par, DefaultCompanyCodeWebSol, "9netoperator");

            //var x = JsonSerializer.ObjectToString(messageBrokerRequest);


            var workflow = new WFOrderPaymentRemind(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}