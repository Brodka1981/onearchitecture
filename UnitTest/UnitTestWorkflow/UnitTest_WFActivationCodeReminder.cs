using Aruba.Business.DTO;
using Aruba.Workflow.Sms;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFActivationCodeReminder : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFActivationCodeReminder_OK()
        {
            var messageBrokerRequest = GetMessageBrokerRequest(true);

            var workflow = new WFActivationCodeReminder(messageBrokerRequest);

            workflow.Run();

            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}