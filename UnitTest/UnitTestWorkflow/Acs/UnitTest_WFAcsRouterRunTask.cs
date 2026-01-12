using Aruba.Workflow.Connectivity.Acs;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DTO = Aruba.Business.DTO.CONNECTIVITY.Acs;

namespace UnitTestWorkflow.Acs
{

    [TestClass]
    public class UnitTest_WFAcsRouterRunTask : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFAcsRouterRunTask_OK()
        {
            var parameters = new DTO.FiberServiceRouterRunTaskRequest();
            parameters.ServiceId = 2222917;
            parameters.TaskCode = "ForceSetupVoip";

            var messageBrokerRequest = GetMessageBrokerRequest(parameters);
            var workflow = new WFAcsRouterRunTask(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess);
        }
    }
}
