using Aruba.Business.ReadModel;
using Aruba.Workflow.Office365.Schedulers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    /// <summary>
    /// Summary description for UnitTest_WFCreateOffice365
    /// </summary>
    [TestClass]
    public class UnitTest_WFProcessOffice365Renew : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFCreateOffice365_OK()
        {
            // Create parameter to pass to workflow
            var ordersToRenew = new OrderToRenew();

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(ordersToRenew);

            // Instantiate workflow 
            var workflow = new WFProcessOffice365Renew(messageBrokerRequest);
            workflow.OnExecuteWorkflow = base.MockOnExecuteWorkflow;

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
