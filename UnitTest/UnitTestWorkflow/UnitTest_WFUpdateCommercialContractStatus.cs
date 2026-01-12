using Aruba.Business.DTO;
using Aruba.Workflow.Operator;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFUpdateCommercialContractStatus : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void UnitTest_WFUpdateCommercialContractStatus_OK()
        {
            ChangeContractStatusRequest input = new ChangeContractStatusRequest
            {
                ContractId = 367,
                StatusId = 1
            };

            var messageBrokerRequest = GetMessageBrokerRequest(input, "Aruba", "admin-cart@aruba.it");
            var workflow = new WFUpdateCommercialContractStatus(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}