using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFProcessOrdersProvisioningConnectivity : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFProcessOrdersProvisioningConnectivity_OK()
        {
            var parameters = new ProcessConnectivityOrdersProvisioningParameter() {
                
            };

            var messageBrokerRequest = GetMessageBrokerRequest(parameters);

            var workflow = new WFProcessOrdersProvisioning(messageBrokerRequest);
            workflow.OnExecuteWorkflow = MockOnExecuteWorkflow;

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}