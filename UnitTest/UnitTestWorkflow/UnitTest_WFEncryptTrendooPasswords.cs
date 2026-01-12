using Aruba.Workflow.Sms;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFEncryptTrendooPasswords : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFEncryptTrendooPasswords_OK()
        {
            var messageBrokerRequest = GetMessageBrokerRequest(true);

            var workflow = new WFEncryptTrendooPasswords(messageBrokerRequest);

            workflow.Run();

            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}