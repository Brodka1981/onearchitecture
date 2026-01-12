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
    public class UnitTest_WFRejectRequestChangeDataNoAuth : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void RejectRequestChangeDataNoAuth_OK()
        {
            var operationPar = new RequestChangeDataNoAuthRejected();
            operationPar.RequestId = Guid.Parse("153a70b9-32ad-492f-984e-a71e77bb236e");
            operationPar.ReasonRefusal = "testReason AMSFONE-103";

            var messageBrokerRequest = GetMessageBrokerRequest(operationPar);

            var workflow = new WFRejectRequestChangeDataNoAuth(messageBrokerRequest);
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}