using Aruba.Business.DTO;
using Aruba.Workflow.Office365.Schedulers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow.Office365
{
    /// <summary>
    /// Summary description for UnitTest_WFDisableMigratedOffice365AutoRecharge
    /// </summary>
    [TestClass]
    public class UnitTest_WFDisableMigratedOffice365AutoRecharge : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFDisableMigratedOffice365AutoRecharge()
        {
            var messageBrokerRequest = GetMessageBrokerRequest(new DisableMigratedOffice365AutoRecharge());
            var workflow = new WFDisableMigratedOffice365AutoRecharge(messageBrokerRequest);
            workflow.OnExecuteWorkflow = base.MockOnExecuteWorkflow;

            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}