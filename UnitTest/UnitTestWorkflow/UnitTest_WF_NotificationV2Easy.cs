using Aruba.Interfaces.Notifications.Model;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Notifications.Notifications;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using DTO = Aruba.Business.Notifications.Model.DTO;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WF_NotificationV2Easy : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFSendSms_OK()
        {
            var userContext = GetUserContext("ARUBA", "expsrv-ntfuser@aruba.it");
            var bl = new SendNotificationBL(userContext);

            var dto = new DTO.SendNotification
            {
                Addresses = new List<string> { "3471210042" },
                NotificationTypeCode = "ExpiringServices",
                ServiceTypeCode = "ExpiringServices",
                Parameters = new DTO.SendNotificationParametersCollection
                {
                    new DTO.SendNotificationParameter { ParameterName = "SERVICENAME", ParameterValue = "NOMESERVIZIO" },
                }
            };

            bl.BuildSendNotificationWorkflowDTO(dto);
            //// Incapsulate parameter in MessageBrokerRequest
            //var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(dto);

            //// Instantiate workflow 
            //var workflow = new WFSendNotificationLow(messageBrokerRequest);

            //// Run workflow
            //workflow.Run();

            //// Test result
            //Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
