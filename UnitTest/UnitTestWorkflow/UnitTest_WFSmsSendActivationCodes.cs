using Aruba.Workflow.Sms;
using Aruba.ServiceReferences;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Aruba.Business.DTO;
using Aruba;
using System.Collections.Generic;
using Aruba.Workflow.ArubaWF.WFNotification;
using System;
using Aruba.Business.DTO.Enums;
using System.Linq;
using System.Text;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFSmsSendActivationCodes : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFSmsSendActivationCodes()
        {


            //var activationCodes = "123456asdqwe";
            //var smsNumber = "+3934000000";
            //var notificationType = Aruba.Business.DTO.Enums.NotificationType.Sms_Send_Activation_Code;
            //var postNotificationEvent = new Aruba.Business.DTO.PostNotificationEvent();
            //postNotificationEvent.CompanyCode = "ARUBA";
            //postNotificationEvent.BrandCode = "Aruba";
            //postNotificationEvent.Username = "170044@aruba.it";
            //postNotificationEvent.LanguageID = 1;
            ////Built Notification DTO
            //postNotificationEvent.NotificationEventParameters = new List<Aruba.Business.DTO.PostNotificationEventParameter>()
            //                    {
            //                        new Aruba.Business.DTO.PostNotificationEventParameter() {Name = "ACTIVATIONCODE", Value = activationCodes},
            //                    };
            //var deliveryData = new List<Aruba.Business.DTO.PostDeliveryData>();
            //deliveryData.Add(new Aruba.Business.DTO.PostDeliveryData() { ID = System.Guid.NewGuid(), Recipient = smsNumber, ChannelID = (int)Aruba.Business.DTO.Enums.DeliveryChannel.Sms  });
            //postNotificationEvent.NotificationTypeID = (int)notificationType;
            //postNotificationEvent.DeliveryData = deliveryData;

            //var notificationSms = new OPSendNotificationEvent(postNotificationEvent);
            //notificationSms.Run();


            ////////////////////

            var parameter = new WFSmsSendActivationCodes_Request() { };
            parameter.MaxAttemps = 12; //if null -->take from config
            var messageBrokerRequest = GetMessageBrokerRequest(parameter);

            var workflow = new WFSmsSendActivationCodes(messageBrokerRequest);

            var s = JsonSerializer.ObjectToString(messageBrokerRequest);

            workflow.Run();

            var result = workflow.Result;


            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());

        }
    }
}
