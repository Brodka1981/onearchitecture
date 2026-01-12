using Aruba.Business.Notifications.Model.DTO;
using Aruba.Workflow.Notifications.Notifications;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_ReplyTo : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void UnitTest_SendMailReplyTo_Ok()
        {
            var request = new OPSendNotification
            {
                DeliveryDataID = 120416,
                NotificationEventID = 96785,
                MessageFormatId = 0,
                ChannelID = 1,
                CertificationType = 0,
                ServiceTypeID = 105
            };

            var messageBrokerRequest = GetMessageBrokerRequest(request);

            var workflow = new WFSendNotificationMedium(messageBrokerRequest);

            workflow.Run();

            Assert.IsTrue(workflow.IsSuccess, "Workflow success");
        }
    }
}
