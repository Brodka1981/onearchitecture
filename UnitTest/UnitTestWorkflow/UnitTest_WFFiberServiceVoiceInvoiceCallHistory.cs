using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFFiberServiceVoiceInvoiceCallHistory : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFUnitTest_WFFiberServiceVoiceInvoiceCallHistory_OK()
        {
            var parameters = new FiberServiceVoiceInvoiceCallHistoryParameters
            {
            };

            var messageBrokerRequest = GetMessageBrokerRequest(parameters);

            var workflow = new WFFiberServiceVoiceInvoiceCallHistory(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

    }
}
