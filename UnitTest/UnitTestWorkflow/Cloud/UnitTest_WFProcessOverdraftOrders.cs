using Aruba;
using Aruba.Business.DTO;
using Aruba.Workflow.Cloud;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DTO = Aruba.Business.DTO;

namespace UnitTestWorkflow.Cloud
{
    [TestClass]
    public class UnitTest_WFProcessOverdraftOrders : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void UnitTest_WFProcessOverdraftOrders_OK()
        {
            var dto = new DTO.ProcessOverdraftOrders
            {
                ForceNegative = null
            };

            var messageBrokerRequest = GetMessageBrokerRequest(dto);
            var workflow = new WFProcessOverdraftOrders(messageBrokerRequest);
            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.Result.Success, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
