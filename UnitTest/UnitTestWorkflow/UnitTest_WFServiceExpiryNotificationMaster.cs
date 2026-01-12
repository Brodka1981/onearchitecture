using Aruba.Business.ReadModel;
using Aruba.Workflow.Operator;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using IM = Aruba.Business.Infrastructure.Model;

namespace UnitTestWorkflow
{
    [TestClass]
    public class UnitTest_WFServiceExpiryNotificationMaster : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void CanReadConfiguration()
        {
            var parameter = new Aruba.Business.DTO.ServiceExpiryNotificationRequest();

            var messageBrokerRequest = GetMessageBrokerRequest(parameter);

            var workflow = new WFServiceExpiryNotificationMaster(messageBrokerRequest);

            workflow.Run();

            var result = workflow.Result;

            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }

        [TestMethod]
        public void CanExecuteWindow()
        {
            var parameter = new Aruba.Business.DTO.ExpiryWindowWorkflowInfo()
            {
                ChannelType = "SMS",
                Duration = 7,
                LanguageCode = "IT",
                ProductCode = "SD",
                ProductType = 1,
                ProductTypeTag = "PostExpiry",
                ServiceDataSourceIdentifier = "[Technorail].[dbo].[USP_GetServicesToNotify_SD]",
                ServiceDataSourceType = (int)IM.Enums.DataSourceType.StoredProc,
                Threshold = 7,
                UserDataSourceIdentifier = "[Technorail].[dbo].[USP_GetCustomerServiceContacts]",
                UserDataSourceType = (int)IM.Enums.DataSourceType.StoredProc,
                WindowID = Guid.NewGuid(),
            };
            //var parameter = new Aruba.Business.DTO.ExpiryWindowWorkflowInfo()
            //{
            //    ProductCode = "DOM",
            //    ChannelType = "SMS",
            //    WindowID = Guid.NewGuid(),
            //    Threshold = 1,
            //    Duration = 3,
            //    ProductTypeTag = "PostExpiry",
            //    LanguageCode = "IT",
            //    ServiceDataSourceIdentifier = "[Technorail].[dbo].[USP_GetServicesToNotify_Hosting]",
            //    ServiceDataSourceType = (int)IM.Enums.DataSourceType.StoredProc,
            //    UserDataSourceIdentifier = "[Technorail].[dbo].[USP_GetCustomerServiceContacts]",
            //    UserDataSourceType = (int)IM.Enums.DataSourceType.StoredProc
            //};

            parameter.Recipients = new List<ServiceExpiryConfigurationRecipient>()
            {
                new ServiceExpiryConfigurationRecipient
                {
                    Index = 1,
                    RecipientCode = RecipientType.AccountCell
                },
                new ServiceExpiryConfigurationRecipient
                {
                    Index = 2,
                    RecipientCode = RecipientType.AccountPhone
                },
                new ServiceExpiryConfigurationRecipient
                {
                    Index = 3,
                    RecipientCode = RecipientType.InvoicingCell
                },
                new ServiceExpiryConfigurationRecipient
                {
                    Index = 4,
                    RecipientCode = RecipientType.InvoicingPhone
                }
            };

            var messageBrokerRequest = GetMessageBrokerRequest(parameter);

            var workflow = new WFServiceExpiryExecuteWindow(messageBrokerRequest);

            workflow.Run();

            var result = workflow.Result;
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}
