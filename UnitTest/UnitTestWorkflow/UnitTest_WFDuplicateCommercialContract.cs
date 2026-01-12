using System;
using Aruba.Business.DTO;
using Aruba.Workflow.Operator;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFDuplicateCommercialContract : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void UnitTest_WFDuplicateCommercialContract_OK()
        {
            DuplicateContractRequest input = new DuplicateContractRequest()
            {
                ContractId = 367,
                NewContractCode = "JB-DUPLICATE-TEST-1",
                NewContractDate = DateTime.UtcNow
            };

            var messageBrokerRequest = GetMessageBrokerRequest(input, "Aruba", "admin-cart@aruba.it");
            var workflow = new WFDuplicateCommercialContract(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}