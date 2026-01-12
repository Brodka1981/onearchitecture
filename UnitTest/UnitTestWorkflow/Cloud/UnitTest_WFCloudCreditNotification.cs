using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Cloud;
using Aruba;
using DTO = Aruba.Business.DTO;
using NTF = Aruba.WebApi.Client.Notifications;

namespace UnitTestWorkflow.Cloud
{
    [TestClass]
    public class UnitTest_WFCloudCreditThresholdNotification : UnitTest_Workflow_Base
    {        
        [TestMethod]
        public void TestOK_Technorail_UsernameExists()
        {
            try
            {

                var request = new DTO.CloudCreditNotificationRequest()
                {
                    Username = "AFR-24467",
                    ThresholdCredit = 10,
                    EventDateTime = DateTime.UtcNow,
                    CreditNotificationType = NTF.NotificationTypes.CreditLimitExausted
                };

                // Incapsulate parameter in MessageBrokerRequest
                var messageBrokerRequest = GetMessageBrokerRequest(request);

                // Instantiate workflow
                var workflow = new WFCloudCreditNotification(messageBrokerRequest);

                // Run workflow
                workflow.Run();

                // Test result
                Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
            }
            catch(WorkflowOperationException woe)
            {
                Assert.Fail(woe.Message);
            }
            catch (Exception e)
            {
                Assert.Fail(e.Message);
            }
        }

        [TestMethod]
        public void TestKO_Technorail_UsernameNotExists()
        {
            try
            {
                var request = new DTO.CloudCreditNotificationRequest()
                {
                    Username = "ThisUserNameNotExists",
                    ThresholdCredit = 10,
                    CreditNotificationType = NTF.NotificationTypes.CreditLimitAlert
                };

                // Incapsulate parameter in MessageBrokerRequest
                var messageBrokerRequest = GetMessageBrokerRequest(request);

                // Instantiate workflow
                var workflow = new WFCloudCreditNotification(messageBrokerRequest);

                // Run workflow
                workflow.Run();

                // Test result
                Assert.IsFalse(workflow.IsSuccess, "Workflow must fail");
                Assert.IsTrue(workflow.Error.MessageCode.Code == MessageCodesCloud.VLD_CLOUD_CREDITNOTIFICATION_CLOUDNOTFOUND.Code);
            }
            catch (WorkflowOperationException woe)
            {
                Assert.Fail(woe.Message);
            }
            catch (Exception e)
            {
                Assert.Fail(e.Message);
            }
        }

        [TestMethod]
        public void TestOK_Technorail_UsernameExists_AutorechargeEnabled()
        {
            try
            {

                var request = new DTO.CloudCreditNotificationRequest()
                {
                    Username = "ARU-2513", 
                    ThresholdCredit = 10,
                    CreditNotificationType = NTF.NotificationTypes.CreditLimitAlert
                };

                // Incapsulate parameter in MessageBrokerRequest
                var messageBrokerRequest = GetMessageBrokerRequest(request);

                // Instantiate workflow
                var workflow = new WFCloudCreditNotification(messageBrokerRequest);

                // Run workflow
                workflow.Run();

                // Test result
                Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
            }
            catch(WorkflowOperationException woe)
            {
                Assert.Fail(woe.Message);
            }
            catch (Exception e)
            {
                Assert.Fail(e.Message);
            }
        }

    }
}
