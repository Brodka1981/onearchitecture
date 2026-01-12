using Aruba.Business.DTO;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFChangeFiberCgnatMode : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFChangeFiberCgnatMode_OK()
        {
            var request = new ChangeFiberCgnatModeRequest
            {
                ServiceId = 2219298,
                Enable = true,
                Note = "Some note (UT)",
                Operator = "WebApi_UTUser"
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFChangeFiberCgnatMode(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}