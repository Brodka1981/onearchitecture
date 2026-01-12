using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net.Http;
using DTO = Aruba.Business.DTO;
using Aruba.WebApi.Infrastructure.Controllers.Notification;
using System;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_Infrastructure_Notification : UnitTest_WebApi_Base<NotificationController>
    {
        [TestMethod]
        public void GetTemplates_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetTemplates");

            // Authenticate login & get token
            var respAuth = Authenticate(GetInfrastructureAdminUser());
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var pageNum = 1;
            var pageSize = 10;
            var companyId = 1;
            var sortBy = "NotificationID";
            var sortMode = "ASC";
            string contains = null;
            int? productId = null;
            int? languageId = null;
            int? channelId = null;
            
            var apiResponse = Controller.GetTemplates(
                pageNum,
                pageSize,
                contains,
                companyId,
                productId,
                languageId,
                channelId,
                sortBy,
                sortMode);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GetTemplateDetails_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetTemplateDetails");

            // Authenticate login & get token
            var respAuth = Authenticate(GetInfrastructureAdminUser());
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            int notificationId = 2222;
            int languageId = 1;
            int channelId = 1;

            var apiResponse = Controller.GetTemplateDetails(notificationId, languageId, channelId);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GetDeliveryData_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetDeliveryData");

            // Authenticate login & get token
            var respAuth = Authenticate(GetInfrastructureAdminUser());
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var pageNum = 1;
            var pageSize = 10;            
            var sortBy = "NOTIFICATIONEVENTID";
            var sortMode = "ASC";
            string contains = null;
            int? statusId = null;
            int? orderId = null;
            int? serviceId = 2447;
            int? serviceTypeId = null;
            int? languageId = null;
            int? channelId = null;
            DateTime? startDate = null;
            DateTime? endDate = null;

            var apiResponse = Controller.GetDeliveryData(
                pageNum: pageNum,
                pageSize: pageSize,
                contains: contains,
                channelId: channelId,
                statusId: statusId,
                languageId: languageId,
                orderId: orderId,
                serviceId: serviceId,
                serviceTypeId: serviceTypeId,
                startDate: startDate,
                endDate: endDate,
                sortBy: sortBy,
                sortMode: sortMode);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GetDeliveryData_ServiceTypeId_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetDeliveryData");

            // Authenticate login & get token
            var respAuth = Authenticate(GetInfrastructureAdminUser());
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var pageNum = 1;
            var pageSize = 100;
            var sortBy = "NOTIFICATIONEVENTID";
            var sortMode = "ASC";
            string contains = null;
            int? statusId = null;
            int? orderId = null;
            int? serviceId = null;
            int? serviceTypeId = 32; //Office365
            int? languageId = null;
            int? channelId = null;
            DateTime? startDate = null;
            DateTime? endDate = null;

            var apiResponse = Controller.GetDeliveryData(
                pageNum: pageNum,
                pageSize: pageSize,
                contains: contains,
                channelId: channelId,
                statusId: statusId,
                languageId: languageId,
                orderId: orderId,
                serviceId: serviceId,
                serviceTypeId: serviceTypeId,
                startDate: startDate,
                endDate: endDate,
                sortBy: sortBy,
                sortMode: sortMode);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GetDeliveryDataDetails_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetDeliveryDataDetails");

            // Authenticate login & get token
            var respAuth = Authenticate(GetInfrastructureAdminUser());
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            System.Guid deliverDataId = new System.Guid("daa4dbd6-437e-42a4-9a13-0769104d971f");

            var apiResponse = Controller.GetDeliveryDataDetails(deliverDataId);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GetLookupValues_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetLookupValues");

            // Authenticate login & get token
            var respAuth = Authenticate(GetInfrastructureAdminUser());
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetLookupValues();
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GetDeliveryDataSummary_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetDeliveryDataSummary");

            // Authenticate login & get token
            var respAuth = Authenticate(GetInfrastructureAdminUser());
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetDeliveryDataSummary(DateTime.Now.AddDays(-30));
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void GetDeliveryDataSyncOperation_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetDeliveryDataSyncOperation");

            // Authenticate login & get token
            var respAuth = Authenticate(GetInfrastructureAdminUser());
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetDeliveryDataSyncOperation();
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        private static DTO.UserAuthData GetInfrastructureAdminUser()
        {
            return new DTO.UserAuthData()
            {
                Login = "admin-infrastructure@aruba.it",
                Password = "123456Ab",
                CompanyCode = "ARUBA",
                RequiredBrandCodes = DefaultRequiredBrandCodes,
                RequiredSubjectTypes = DefaultRequiredSubjectTypes,
                RequiredRoles = DefaultRequiredRoles,
            };
        }
    }
}
