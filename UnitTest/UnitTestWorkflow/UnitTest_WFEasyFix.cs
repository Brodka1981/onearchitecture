using Aruba.Business.DTO;
using Aruba.Workflow.Operator;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFEasyFix : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void UnitTest_FixGatewayEdgeCommercialContract_OK()
        {
            var request = new WFFixGatewayEdgeCommercialContract_Request { };
            var messageBrokerRequest = GetMessageBrokerRequest(request, "Aruba", "op-admin@aruba.it");
            var workflow = new WFFixGatewayEdgeCommercialContract(messageBrokerRequest);
            workflow.OnExecuteWorkflow = MockOnExecuteWorkflow;
            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

    }
}
