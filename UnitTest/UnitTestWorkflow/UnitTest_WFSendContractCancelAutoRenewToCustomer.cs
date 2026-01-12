using Aruba.Business.DTO;
using Aruba.Workflow.Operator;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFSendContractCancelAutoRenewToCustomer : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void UnitTest_WFSendContractCancelAutoRenewToCustomer_Ok()
        {
            var request = new CommercialContractCancelAutomaticRenewalMailCustomer
            {
                ContractId = 1981
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request, "ARUBA", "1666737@aruba.it");

            var workflow = new WFSendContractCancelAutoRenewToCustomer(messageBrokerRequest);

            workflow.Run();

            Assert.IsTrue(workflow.IsSuccess && workflow.Result, "Workflow success");
        }
    }
}
