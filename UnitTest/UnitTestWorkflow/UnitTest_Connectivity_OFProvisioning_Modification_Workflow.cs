using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_Connectivity_OFProvisioning_Modification_Workflow : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFStartFiberModification_OK()
        {
            // Instantiate workflow
            var request = new StartFiberModificationRequest
            {
                ServiceId = 123456
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFStartFiberModification(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}