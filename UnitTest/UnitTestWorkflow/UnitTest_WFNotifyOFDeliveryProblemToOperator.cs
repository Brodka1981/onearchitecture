using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Workflow.Connectivity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFNotifyOFDeliveryProblemToOperator : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFNotifyOFDeliveryProblemToOperator_OK()
        {
            var parameters = new OFDeliveryProblemOperatorNotification
            {
                EventType = FiberServiceEventType.ActivationSuspended,
                OrderCodeOLO = "ARU_87101970",
                ReasonCode = "D05",
                ReasonMessage = "Irreperibilità cliente on-field",
                PinCode = "0243kdds2",
                Note = "nessuno presente all'appuntamento",
                NotificationDate = DateTime.Now
            };

            var messageBrokerRequest = GetMessageBrokerRequest(parameters);
            var workflow = new WFNotifyOFDeliveryProblemToOperator(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}