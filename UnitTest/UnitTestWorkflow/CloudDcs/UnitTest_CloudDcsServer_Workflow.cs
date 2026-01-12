using Aruba.Business.DTO;
using Aruba.Business.ReadModel.Enums;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.ArubaWF.DcServices.CloudDcs;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Web.UI;
using System;
using System.Linq;

namespace UnitTestWorkflow.CloudDcs
{
    [TestClass]
    public class UnitTest_CloudDcsServer_Workflow : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void Test_WFCloudDcsSetServiceCustomName_OK()
        {
            // Create parameter to pass to workflow
            var param = new CloudDcsSetServiceCustomNameParameter()
            {
                CustomName = "TestCustomerName",
                ServiceId = 52586,
                ServiceType = Aruba.Business.DTO.Enums.MyDatacenterModuleType.Server
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(param);

            string serialized = Aruba.JsonSerializer.ObjectToString(messageBrokerRequest);

            // Instantiate workflow
            var workflow = new WFCloudDcsSetServiceCustomName(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_WFCloudDcsServerPostReboot_OK()
        {
            // Create parameter to pass to workflow
            var param = new CloudDcsServerPostRebootParameter()
            {
                CheckOnly = false,
                ClientIP = "127.0.0.1",
                ServiceId = 52586,
                UserName = "10772000@aruba.it",
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(param);

            string serialized = Aruba.JsonSerializer.ObjectToString(messageBrokerRequest);

            // Instantiate workflow
            var workflow = new WFCloudDcsServerPostReboot(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_WFCloudDcsDeletePleskLicense_OK()
        {
            // Create parameter to pass to workflow
            RequestTerminateKey param = new RequestTerminateKey()
            {
                IsCustomerRequest = false,
                LicenseCode = "PLSK.12329343.0000",
                ServiceID = 52796,
                NameTabService = "serverdedicati"
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(param);

            string serialized = Aruba.JsonSerializer.ObjectToString(messageBrokerRequest);

            // Instantiate workflow
            var workflow = new WFCloudDcsDeletePleskLicense(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_WFCloudDcsActivateARU_OK()
        {
            // Create parameter to pass to workflow
            var param = new CloudDcsActivateARU()
            {
                  Active = true,

            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(param);

            string serialized = Aruba.JsonSerializer.ObjectToString(messageBrokerRequest);

            // Instantiate workflow
            var workflow = new WFCloudDcsActivateARU(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        //[TestMethod]
        //public void Test_WFCloudDcsCreateARU_OK()
        //{
        //    // Create parameter to pass to workflow
        //    var param = new CloudDcsCreateARU()
        //    {
        //         IDAnagrafica = 0,
        //          Login = null,
        //           MultiOrderId = "MO14940508"


        //    };

        //    // Incapsulate parameter in MessageBrokerRequest
        //    var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(param);

        //    string serialized = Aruba.JsonSerializer.ObjectToString(messageBrokerRequest);

        //    // Instantiate workflow
        //    var workflow = new OPCloudDcsCreateARU(messageBrokerRequest);

        //    // Run workflow
        //    workflow.Run();

        //    // Test result
        //    Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        //}


        [TestMethod]
        public void Test_WFCloudDcsMigrationAccounts_OK()
        {
            // Create parameter to pass to workflow
            var param = new CloudDcsMigrationParameter()
            {
                Logins = new System.Collections.Generic.List<string>() { "10774398@aruba.it" },
                IsAsync = false
            };

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = MessageBrokerRequest.NewMessageBrokerRequest(param);

            string serialized = Aruba.JsonSerializer.ObjectToString(messageBrokerRequest);

            // Instantiate workflow
            var workflow = new WFCloudDcsMigrationAccounts(messageBrokerRequest);

            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
