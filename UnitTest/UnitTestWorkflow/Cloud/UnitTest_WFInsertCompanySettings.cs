using System;
using System.Collections.Generic;
using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.WFDummy;
using Aruba.Workflow.Cloud.WFCompaniesCloud;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWorkflow.Cloud
{
    [TestClass]
    public class UnitTest_WFInsertCompanySettings
    {
        [TestMethod]
        public void Test_InsertNewCloudCompanySetting()
        {
            // Create parameter to pass to workflow
            var cs = new CloudCompanySetting()
            {
                CompanyID = 1,
                Key = "Test_" + DateTime.Now.ToString("yy-MM-dd HH:mm:ss"),
                Value = "1"
            };

            var csList = new List<CloudCompanySetting>();
            csList.Add(cs);

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(csList);

            // Instantiate workflow
            var workflow = new WFInsertCompanySettings(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_InsertExistsCloudCompanySetting()
        {
            // Create parameter to pass to workflow
            var cs = new CloudCompanySetting()
            {
                CompanyID = 1,
                Key = "Test",
                Value = "1"
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(cs);

            // Instantiate workflow
            var workflow = new WFInsertCompanySettings(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsFalse(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_InsertCloudCompanySetting_CompanyNotValid()
        {
            // Create parameter to pass to workflow
            var cs = new CloudCompanySetting()
            {
                CompanyID = -1,
                Key = "Test",
                Value = "1"
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(cs);

            // Instantiate workflow
            var workflow = new WFInsertCompanySettings(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsFalse(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_InsertCloudCompanySetting_KeyNotValid()
        {
            // Create parameter to pass to workflow
            var cs = new CloudCompanySetting()
            {
                CompanyID = -1,
                Key = "",
                Value = "1"
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(cs);

            // Instantiate workflow
            var workflow = new WFInsertCompanySettings(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsFalse(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_InsertCloudCompanySetting_ValueNotValid()
        {
            // Create parameter to pass to workflow
            var cs = new CloudCompanySetting()
            {
                CompanyID = -1,
                Key = "Pippo",
                Value = ""
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(cs);

            // Instantiate workflow
            var workflow = new WFInsertCompanySettings(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsFalse(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
