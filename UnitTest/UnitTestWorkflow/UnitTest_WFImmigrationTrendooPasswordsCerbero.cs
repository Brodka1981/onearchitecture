using Aruba.Workflow.Sms;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFImmigrationTrendooPasswordsCerbero : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_UnitTest_WFImmigrationTrendooPasswordsCerbero_OK()
        {
            var messageBrokerRequest = GetMessageBrokerRequest(true);

            var workflow = new WFImmigrationTrendooPasswordsCerbero(messageBrokerRequest);

            workflow.Run();

            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}