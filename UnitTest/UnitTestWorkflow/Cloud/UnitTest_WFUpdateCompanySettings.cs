using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Cloud;
using Aruba.Workflow.Cloud.WFCompaniesCloud;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace UnitTestWorkflow.Cloud
{
    [TestClass]
    public class UnitTest_WFUpdateCompanySettings : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_UpdateExistingCompanySetting()
        {
            // Create parameter to pass to workflow
            var cs = new CloudCompanySetting()
            {
                CompanyID = 1,
                Key = "Test",
                Value = "Updated on " + DateTime.Now.ToString("yy-MM-dd HH:mm:ss"), 
                Status = CloudCompanySettingsStatus.Active
            };

            var csList = new List<CloudCompanySetting>();
            csList.Add(cs);

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(csList);

            // Instantiate workflow
            var workflow = new WFUpdateCompanySettings(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_WFMakeCloudAutoRecharge_OrderID_SendMail_OK()
        {
            // Create parameter to pass to workflow
            var cs = new MakeCloudAutoRechargeParameter()
            {
               CloudComputingId = 35764,
               OrderId = 53809044,
               SendMail = true
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(cs);

            // Instantiate workflow
            var workflow = new WFMakeCloudAutoRecharge(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsFalse(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_WFMakeCloudAutoRecharge_OrderID_OK()
        {
            // Create parameter to pass to workflow
            var cs = new MakeCloudAutoRechargeParameter()
            {
                CloudComputingId = 35764,
                OrderId = 53809044,
                SendMail = false
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(cs);

            // Instantiate workflow
            var workflow = new WFMakeCloudAutoRecharge(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsFalse(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_WFMakeCloudAutoRecharge_SendMail_OK()
        {
            // Create parameter to pass to workflow
            var cs = new MakeCloudAutoRechargeParameter()
            {
                CloudComputingId = 35764,
                SendMail = true
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(cs);

            // Instantiate workflow
            var workflow = new WFMakeCloudAutoRecharge(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsFalse(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_UpdateNotExistCompanySetting()
        {
            // Create parameter to pass to workflow
            var cs = new CloudCompanySetting()
            {
                CompanyID = 1,
                Key = "TestNonEsiste",
                Value = "Updated on " + DateTime.Now.ToString("yy-MM-dd HH:mm:ss")
            };

            var csList = new List<CloudCompanySetting>();
            csList.Add(cs);

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(csList);

            // Instantiate workflow
            var workflow = new WFUpdateCompanySettings(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsFalse(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_UpdateCloudCompanySetting_CompanyNotValid()
        {
            // Create parameter to pass to workflow
            var cs = new CloudCompanySetting()
            {
                CompanyID = -1,
                Key = "Test",
                Value = "1"
            };

            var csList = new List<CloudCompanySetting>();
            csList.Add(cs);

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(csList);

            // Instantiate workflow
            var workflow = new WFUpdateCompanySettings(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsFalse(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_UpdateCloudCompanySetting_KeyNotValid()
        {
            // Create parameter to pass to workflow
            var cs = new CloudCompanySetting()
            {
                CompanyID = -1,
                Key = "",
                Value = "1"
            };

            var csList = new List<CloudCompanySetting>();
            csList.Add(cs);

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(csList);

            // Instantiate workflow
            var workflow = new WFUpdateCompanySettings(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsFalse(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_UpdateCloudCompanySetting_ValueNotValid()
        {
            // Create parameter to pass to workflow
            var cs = new CloudCompanySetting()
            {
                CompanyID = -1,
                Key = "Pippo",
                Value = ""
            };

            var csList = new List<CloudCompanySetting>();
            csList.Add(cs);

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(csList);

            // Instantiate workflow
            var workflow = new WFUpdateCompanySettings(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsFalse(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_UpdateCloudCompanySetting_StatusNotValid()
        {
            // Create parameter to pass to workflow
            var cs = new CloudCompanySetting()
            {
                CompanyID = -1,
                Key = "Pippo",
                Value = "Pluto"
            };

            //Company Setting has Status = 0

            var csList = new List<CloudCompanySetting>();
            csList.Add(cs);

            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(csList);
            var workflow = new WFUpdateCompanySettings(messageBrokerRequest);
            workflow.Run();

            Assert.IsFalse(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_UpdateCloudCompanySetting_DeleteUpdateRestoreUpdate()
        {
            // Create parameter to pass to workflow
            var cs = new CloudCompanySetting()
            {
                CompanyID = 1,
                Key = "Test",
                Value = "1",
                Status = CloudCompanySettingsStatus.Deleted
            };

            var csList = new List<CloudCompanySetting>();
            csList.Add(cs);

            // Delete
            var deleteMBReq = MessageBrokerRequest.NewMessageBrokerRequest(csList);
            var deleteWF = new WFUpdateCompanySettings(deleteMBReq);
            deleteWF.Run();
            Assert.IsTrue(deleteWF.IsSuccess, "Workflow not success: {0}", deleteWF.GetErrorDescription());

            // Update
            cs.Value = "2";
            var updateFailMBReq = MessageBrokerRequest.NewMessageBrokerRequest(csList);
            var updateFailWF = new WFUpdateCompanySettings(updateFailMBReq);
            updateFailWF.Run();
            Assert.IsFalse(updateFailWF.IsSuccess, "Workflow not success: {0}", updateFailWF.GetErrorDescription());

            // Restore and update
            cs.Status = CloudCompanySettingsStatus.Active;
            cs.Value = "2";
            var updateMBReq = MessageBrokerRequest.NewMessageBrokerRequest(csList);
            var updateWF = new WFUpdateCompanySettings(updateMBReq);
            updateWF.Run();
            Assert.IsTrue(updateWF.IsSuccess, "Workflow not success: {0}", updateWF.GetErrorDescription());
        }
    }
}
