using Aruba.Business.DTO;
using Aruba.ServiceReferences;
using Aruba.WebApi.Operator.Controllers;
using Aruba.Workflow.Operator;
using Aruba.Workflow.WebApi.Controllers.Contact;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Net;
using System.Net.Http;
using UnitTestWorkflow;
using DTO = Aruba.Business.DTO;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WFSubmitRequestChangeDataNoAuth : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void SubmitRequestChangeDataNoAuth_OK()
        {
            var operationPar = new RequestChangeDataNoAuthSubmitRequest();
            //operationPar.RequestId = Guid.Parse("D5C30DAC-FBF5-4DEB-BFD5-F0F3932F54BC");
            operationPar.RequestId = Guid.Parse("6FF05DF7-8968-42ED-8961-10F8259ACF8B");

            operationPar.InsOTPEmailValidDate = DateTime.Now;
            operationPar.InsOTPEmailValidIP = "192.168.1.2";
            operationPar.InsOTPSMSValidDate = DateTime.Now;
            operationPar.InsOTPSMSValidIP= "192.168.1.3";

            var messageBrokerRequest = GetMessageBrokerRequest(operationPar);

            var workflow = new WFSubmitRequestChangeDataNoAuth(messageBrokerRequest);
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}