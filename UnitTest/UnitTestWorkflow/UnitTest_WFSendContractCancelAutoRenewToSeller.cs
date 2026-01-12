using Aruba.Business.DTO;
using Aruba.Workflow.Operator;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFSendContractCancelAutoRenewToSeller : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void UnitTest_WFSendContractCancelAutoRenewToSeller_Ok()
        {
            var request = new CommercialContractCancelAutomaticRenewalMailSeller
            {
                ContractId = 1981
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request, "ARUBA", "1666737@aruba.it");

            var workflow = new WFSendContractCancelAutoRenewToSeller(messageBrokerRequest);

            workflow.Run();

            Assert.IsTrue(workflow.IsSuccess && workflow.Result, "Workflow success");
        }
    }
}
