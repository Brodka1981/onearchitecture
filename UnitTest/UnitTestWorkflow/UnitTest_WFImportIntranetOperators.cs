using Aruba.Business.DTO;
using Aruba.Workflow.Operator;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFImportIntranetOperators : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFImportIntranetOperators()
        {
            var messageBrokerRequest = GetMessageBrokerRequest(new WFImportIntranetOperators_Request(), "Aruba", "admin-cart@aruba.it");
            var workflow = new WFImportIntranetOperators(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
