using Aruba.Business.DTO;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFProcessFiberMigrationStatusExpired : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFProcessFiberMigrationStatusExpired_OK()
        {
            var parameters = new ProcessFiberMigrationStatusExpiredParameter
            {
                FiberMigrationRequestCanceledExpirationAfterHours = 48,
                FiberMigrationRequestSentExpirationAfterHours = 72
            };

            var messageBrokerRequest = GetMessageBrokerRequest(parameters);
            var workflow = new WFProcessFiberMigrationStatusExpired(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}