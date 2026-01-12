using Aruba.Business.DTO;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFResumeFiberService : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFResumeFiberService_OK()
        {
            var parameters = new ResumeFiberServiceRequest
            {
                ServiceId = 2214179,
                IsAutomaticOperation = false,
                Operator = "unit.test",
                Note = "Some test note (Test_WFResumeFiberService_OK)."
            };

            var messageBrokerRequest = GetMessageBrokerRequest(parameters);
            var workflow = new WFResumeFiberService(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}