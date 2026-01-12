using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DTO = Aruba.Business.DTO.CONNECTIVITY.Acs;

namespace UnitTestWorkflow.Acs
{

    [TestClass]
    public class UnitTest_WFAcsSetArubaCpe : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFAcsSetArubaCpe_OK()
        {
            var parameters = new DTO.FiberServiceSetArubaCpeRequest();
            parameters.IsCpePresent = true;
            parameters.ServiceId = 2222917;
            
            var messageBrokerRequest = GetMessageBrokerRequest(parameters);
            var workflow = new WFAcsSetArubaCpe(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess);
        }
    }
}
