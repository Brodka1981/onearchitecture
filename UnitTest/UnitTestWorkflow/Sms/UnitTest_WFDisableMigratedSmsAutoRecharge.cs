using Aruba.Business.DTO;
using Aruba.Workflow.Sms;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow.Sms
{
    /// <summary>
    /// Summary description for UnitTest_WFDisableMigratedSmsAutoRecharge
    /// </summary>
    [TestClass]
    public class UnitTest_WFDisableMigratedSmsAutoRecharge : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFDisableMigratedSmsAutoRecharge()
        {
            var messageBrokerRequest = GetMessageBrokerRequest(new DisableMigratedSmsAutoRecharge());
            var workflow = new WFDisableMigratedSmsAutoRecharge(messageBrokerRequest);
            workflow.OnExecuteWorkflow = base.MockOnExecuteWorkflow;

            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}