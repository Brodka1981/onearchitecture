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
    public class UnitTest_WFAcceptRequestAutoRequestChangeDataNoAuth : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void CreateOrUpdateRequestDraft_OK()
        {
            var operationPar = new RequestChangeDataNoAuthAcceptRequestAuto();
            operationPar.RequestId = Guid.Parse("98ADC4EB-0498-4940-8B91-A7450A345916");
          

            var messageBrokerRequest = GetMessageBrokerRequest(operationPar);

            var workflow = new WFAcceptRequestAutoRequestChangeDataNoAuth(messageBrokerRequest);
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}