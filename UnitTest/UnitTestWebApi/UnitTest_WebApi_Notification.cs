using System.Linq;
using Aruba.Workflow.WebApi.Controllers.Notifications;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net.Http;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_Notification : UnitTest_WebApi_Base<NotificationsController>
    {
        private const string DESCRIPTION = "PLEASE DO NOT REMOVE";

        #region Tests for method: Get

        [TestMethod]
        public void TestGetAllNotifications_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "Get");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);
            
            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.Get();
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void TestGetNotificationsByNotificationTypeID_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "Get");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare data
            int? notificationTypeID = 100;
            int? productFamilyID = null;
            int? productID = null;
            int? serviceTypeID = null;
            bool? includeReadAndExpired = false;

            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.Get(notificationTypeID, productFamilyID, productID, serviceTypeID,
                includeReadAndExpired);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void TestGetNotificationsByProductFamilyID_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "Get");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare data
            int? notificationTypeID = null;
            int? productFamilyID = 100;
            int? productID = null;
            int? serviceTypeID = null;
            bool? includeReadAndExpired = false;

            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.Get(notificationTypeID, productFamilyID, productID, serviceTypeID,
                includeReadAndExpired);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void TestGetNotificationsByProductID_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "Get");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare data
            int? notificationTypeID = null;
            int? productFamilyID = null;
            int? productID = 100;
            int? serviceTypeID = null;
            bool? includeReadAndExpired = false;

            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.Get(notificationTypeID, productFamilyID, productID, serviceTypeID,
                includeReadAndExpired);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void TestGetNotificationsByServiceTypeID_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "Get");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare data
            int? notificationTypeID = null;
            int? productFamilyID = null;
            int? productID = 100;
            int? serviceTypeID = null;
            bool? includeReadAndExpired = false;
            int? numberOfPage = 1;
            int? pageSize = 2;

            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.Get(notificationTypeID, productFamilyID, productID, serviceTypeID,
                includeReadAndExpired, numberOfPage, pageSize);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void TestGetNotificationEvents_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "Get");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare data

            int? serviceID = 40238;
            int? numberOfPage = 1;
            int? pageSize = 2;

            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.GetNotificationEvents(null, null, null, null, null, null, null, serviceID, null, null, null, numberOfPage, pageSize);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        #endregion

        #region Tests for method: PutReadNotificationEvent

        [TestMethod]
        public void TestPutReadNotificationEvent_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PutReadNotificationEvent");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare data
            var apiResponseGet = Controller.Get();
            Aruba.Business.ReadModel.NotificationEvent notification;
            int notificationEventID;

            if (apiResponseGet.Body is ReadModel.NotificationEventResult
                && ((notification =
                    ((ReadModel.NotificationEventResult)apiResponseGet.Body).NotificationEvents.FirstOrDefault(
                        x => !x.IsRead && x.Description != DESCRIPTION)) != null))
                notificationEventID = notification.NotificationEventID;
            else
                return;

            // Validate parameter
            var apiResponseValidate = ValidateParameter((ReadModel.NotificationEventResult)apiResponseGet.Body);
            Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.PutReadNotificationEvent(new DTO.ReadNotificationDetails { NotificationEventID = notificationEventID });
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        #endregion
    }
}
