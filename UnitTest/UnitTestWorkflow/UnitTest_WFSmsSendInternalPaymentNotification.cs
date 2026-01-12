using Aruba.Business.DTO;
using Aruba.Workflow.ArubaWF.WFNotification;
using Aruba.Workflow.Sms;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFSmsSendInternalPaymentNotification : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFSmsSendInternalPaymentNotification()
        {
            var messageBrokerRequest = GetMessageBrokerRequest(new WFSmsSendInternalPaymentNotification_Request());

            var workflow = new WFSmsSendInternalPaymentNotification(messageBrokerRequest);

            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_WFSmsSendInternalPaymentNotification2()
        {
            var postNotificationEvent = new Aruba.Business.DTO.PostNotificationEvent();
            postNotificationEvent.CompanyCode = "ARUBA";
            postNotificationEvent.BrandCode = "Aruba";
            postNotificationEvent.Username = "123456@aruba.it";
            postNotificationEvent.LanguageID = 1;
            postNotificationEvent.OrderID = 123456;
            //Built Notification DTO
            postNotificationEvent.NotificationEventParameters = new List<Aruba.Business.DTO.PostNotificationEventParameter>()
                                    {
                                        new Aruba.Business.DTO.PostNotificationEventParameter() {Name = "PRICE", Value = "100,5"},
                                        new Aruba.Business.DTO.PostNotificationEventParameter() {Name = "ORDERID", Value = "123456"},
                                    };
            var notificationType = Aruba.Business.DTO.Enums.NotificationType.Internal_Payment_Notification;
            //string wF_Assembly = "Aruba.Workflow.ArubaWF";
            //string wF_Class = "Aruba.Workflow.ArubaWF.WFNotification.WFSendNotificationEvent";

            var deliveryData = new List<Aruba.Business.DTO.PostDeliveryData>();
            deliveryData.Add(new Aruba.Business.DTO.PostDeliveryData() { ID = Guid.NewGuid(), Recipient = "teststaging@staff.aruba.it", ChannelID = 1 });
            postNotificationEvent.NotificationTypeID = (int)notificationType;
            postNotificationEvent.DeliveryData = deliveryData;
            var notificationSms = new OPSendNotificationEvent(postNotificationEvent);
            notificationSms.Run();
            var resultDelivery = notificationSms.Result.DeliveryData.First();

            // Test result
            Assert.IsTrue(resultDelivery.Success, "Workflow not success: {0}", "");
        }
    }
}
