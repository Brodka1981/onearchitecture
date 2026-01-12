using Aruba.Business.DTO;
using Aruba.Workflow.Sms;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFSmsResendActivationCode : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFSmsResendActivationCode_OK()
        {
            var parameter = new SmsResendActivationCodeRequest { ProfileName = "Sms48446" };

            var messageBrokerRequest = GetMessageBrokerRequest(parameter);

            var workflow = new WFSmsResendActivationCode(messageBrokerRequest);

            workflow.Run();

            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}