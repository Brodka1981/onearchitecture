using Aruba.Business.DTO;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFProcessFiberRadiusProvisioning : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFProcessFiberRadiusProvisioning_OK()
        {
            var parameters = new ProcessFiberRadiusProvisioningParameter();

            var messageBrokerRequest = GetMessageBrokerRequest(parameters);
            var workflow = new WFProcessFiberRadiusProvisioning(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}