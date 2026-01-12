using Aruba.Business.DTO;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow.Connectivity
{
    [TestClass]
    public class UnitTest_WFCleanFiberCartSavedOfferConfigurations : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFCleanFiberCartSavedOfferConfigurations_OK()
        {
            var request = new CleanFiberCartSavedOfferConfigurationsParameter();

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFCleanFiberCartSavedOfferConfigurations(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
