using Aruba.Business.DTO;
using Aruba.WebApi.Client.Notifications;
using Aruba.Workflow.Cloud;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace UnitTestWorkflow.Cloud
{
    [TestClass]
    public class UnitTest_WFInactiveUserManagement : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_ExtraCredit()
        {
            var activateCloudOrdersDTO = new InactiveUserManagement()
            {
                FlowType = InactiveUserManagement.FlowType_ExtraCredit
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(activateCloudOrdersDTO);

            // Instantiate workflow
            var workflow = new WFInactiveUserManagement(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsNotNull(workflow.Result);
            Assert.IsNotNull(workflow.Result.LogByUserId);
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_UserInactivity()
        {
            var activateCloudOrdersDTO = new InactiveUserManagement()
            {
                FlowType = InactiveUserManagement.FlowType_UserInactivity
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(activateCloudOrdersDTO);

            // Instantiate workflow
            var workflow = new WFInactiveUserManagement(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsNotNull(workflow.Result);
            Assert.IsNotNull(workflow.Result.LogByUserId);
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_FirstAccessUser()
        {
            var activateCloudOrdersDTO = new InactiveUserManagement()
            {
                FlowType = InactiveUserManagement.FlowType_FirstAccessUser
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(activateCloudOrdersDTO);

            // Instantiate workflow
            var workflow = new WFInactiveUserManagement(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsNotNull(workflow.Result);
            Assert.IsNotNull(workflow.Result.LogByUserId);
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_UserSuspended()
        {
            var activateCloudOrdersDTO = new InactiveUserManagement()
            {
                FlowType = InactiveUserManagement.FlowType_UserSuspended
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(activateCloudOrdersDTO);

            // Instantiate workflow
            var workflow = new WFInactiveUserManagement(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsNotNull(workflow.Result);
            Assert.IsNotNull(workflow.Result.LogByUserId);
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_UsersWithoutAutorecharge()
        {
            var activateCloudOrdersDTO = new InactiveUserManagement()
            {
                FlowType = InactiveUserManagement.FlowType_Autorecharge
            };
        
            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(activateCloudOrdersDTO);
        
            // Instantiate workflow
            var workflow = new WFInactiveUserManagement(messageBrokerRequest);
        
            // Run workflow
            workflow.Run();
        
            // Test result
            Assert.IsNotNull(workflow.Result);
            Assert.IsNotNull(workflow.Result.LogByUserId);
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_SendMail()
        {
            var recipients = new List<Recipient>
            {
                new Recipient("simone.fantini@consultant.aruba.it", AddressTypes.Mail)
            };

            NotificationsCaller.SendNotification(
                serviceType: "CLOUD",
                notificationType: "Conversion12_CreditUsageReminder_2",
                languageIsoCode: "it",
                recipients: recipients,
                parameters: new List<Parameter>
                {
                    new Parameter("CREDIT", 10m.ToString()),
                    new Parameter("CREDIT_END_DATE", JsonConvert.SerializeObject(DateTime.Now)?.Trim('"')),
                    new Parameter("USERNAME", "ARU-TEST")
                }
            );
        }
    }
}
