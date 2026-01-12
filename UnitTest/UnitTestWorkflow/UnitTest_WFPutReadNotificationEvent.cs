using System;
using Aruba.MessageBrokerSystem.Entities;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Aruba.Workflow.ArubaWF.WFNotification;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFPutReadNotificationEvent
    {
        [TestMethod]
        public void TestWFPutReadNotificationEvent_OK()
        {
            // Create parameter to pass to workflow
            var readNotificationDetails = new DTO.ReadNotificationDetails { NotificationEventID = 1 };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(readNotificationDetails);

            // Instantiate workflow 
            var workflow = new WFPutReadNotificationEvent(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
