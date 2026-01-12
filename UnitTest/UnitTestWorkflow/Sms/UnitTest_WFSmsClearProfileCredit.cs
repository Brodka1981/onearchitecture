using Aruba.Business.DTO;
using Aruba.Workflow.Sms;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow.Sms
{
    [TestClass]
    public class UnitTest_WFSmsClearProfileCredit : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFSmsClearProfileCredit()
        {
            //select IDSmsMobyt, IDSubAccount, FlagUsaTrendoo as IsTrendo, DataUltimoAzzeramentoCredito AS LastClearCreditDate, IdentificativoMobyt as MobytIdentifier, UsernameMobyt AS ProfileName from SmsMobyt where IDSmsMobyt = 51989

            var requestDTO = new SmsClearProfileCreditInternal()
            {
                IdSmsMobyt = 51573,
                IdSubAccount = 7744,
                IsTrendoo = true,
                LastClearCreditDate = null,
                MobytIdentifier = null,
                ProfileName = "Sms1000000321"
            };

            var messageBrokerRequest = GetMessageBrokerRequest(requestDTO);
            var workflow = new WFSmsClearProfileCredit(messageBrokerRequest);

            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}