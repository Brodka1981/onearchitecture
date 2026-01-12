using Aruba;
using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.DcServices;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_DcServices_CancelExpiredOrders : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFCancelExpiredSDOrders_OK()
        {
            // Instantiate workflow
            var request = new CancelExpiredDcServicesOrdersParameter
            {
                NumDaysBefore = 90,
                NumRecMax = 1000
            };

            MessageBrokerRequest messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFCancelExpiredDcServicesOrders(messageBrokerRequest);
            var s = JsonSerializer.ObjectToString(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}