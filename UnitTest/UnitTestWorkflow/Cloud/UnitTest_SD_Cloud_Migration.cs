using Aruba;
using Aruba.Workflow.Cloud;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DTO = Aruba.Business.DTO;
using System;

namespace UnitTestWorkflow.Cloud
{
    [TestClass]
    public class UnitTest_SD_Cloud_Migration : UnitTest_Workflow_Base
    {
        private const string ServiceType_OpenStackPro = "CloudServer.OpenStackPro";
        private const string ServiceType_Backup = "CloudBackup";

        [TestMethod]
        public void Test_ChangeCloudOwnership()
        {
            var dto = new DTO.ChangeCloudOwnershipRequest
            {
                IDLogin = 10134177,
                NewIDLogin= 10134273
            };

            var messageBrokerRequest = GetMessageBrokerRequest(dto);
            var workflow = new WFChangeCloudOwnership(messageBrokerRequest);
            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_WFAddCloudUser()
        {
            var dto = new DTO.AddCloudUserRequest
            {
                CompanyID = 1,
                IDLogin = 10134177,
                CloudServices = new System.Collections.Generic.List<DTO.CloudService>
                {
                    /*new DTO.CloudService
                    {
                        DataCenterID = 1,
                        NewExpiryDate = DateTime.Now.AddMonths(1),
                        ServiceID = "33230",
                        ServiceType = ServiceType_OpenStackPro
                    },
                    new DTO.CloudService
                    {
                        DataCenterID = 1001,
                        NewExpiryDate = DateTime.Now.AddMonths(1),
                        ServiceID = "2910",
                        ServiceType = ServiceType_Backup
                    }*/
                }
            };

            var messageBrokerRequest = GetMessageBrokerRequest(dto);
            var workflow = new WFAddCloudUser(messageBrokerRequest);
            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void Test_WFAddCloudServices()
        {
            var dto = new DTO.AddCloudServicesRequest
            {
                UserName = "ARUSD-24484",
                CloudServices = new System.Collections.Generic.List<DTO.CloudService>
                {
                    new DTO.CloudService
                    {
                        DataCenterID = 1,
                        NewExpiryDate = DateTime.Now.AddMonths(1),
                        ServiceID = "33230",
                        ServiceType = ServiceType_OpenStackPro
                    },
                    new DTO.CloudService
                    {
                        DataCenterID = 1001,
                        NewExpiryDate = DateTime.Now.AddMonths(1),
                        ServiceID = "2910",
                        ServiceType = ServiceType_Backup
                    }
                }
            };

            var messageBrokerRequest = GetMessageBrokerRequest(dto);
            var workflow = new WFAddCloudServices(messageBrokerRequest);
            // Run workflow
            workflow.Run();

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
