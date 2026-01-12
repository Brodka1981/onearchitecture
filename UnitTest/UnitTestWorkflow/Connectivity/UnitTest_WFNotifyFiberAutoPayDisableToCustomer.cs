using Aruba.Business.DTO;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace UnitTestWorkflow.Connectivity
{
    [TestClass]
    public class UnitTest_WFNotifyFiberAutoPayDisableToCustomer : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFNotifyFiberAutoPayDisableToCustomer_OK()
        {
            var request = new FiberAutoPayDisableCustomerNotification
            {
                ServiceId = 123456,
                EventId = Guid.NewGuid().ToString()
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);
            var workflow = new WFNotifyFiberAutoPayDisableToCustomer(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
