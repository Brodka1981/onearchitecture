using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.WebApi.Connectivity.Controllers.Fastweb;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Net.Http;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_FastwebDeliveryNotice : UnitTest_WebApi_Base<FastwebDeliveryNoticeController>
    {
        [TestMethod]
        public void Test_PostManualActivationStart_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostManualActivationStart");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var activationStartNotice = new FWManualActivationStartNotice
            {
                ServiceId = 123456,
                OrderCode = "OR-123456",
                ActivationRequestDate = DateTime.Now
            };

            // Call WebAPi
            var apiResponse = Controller.PostManualActivationStart(activationStartNotice);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_PostManualActivationStatusUpdate_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostManualActivationStatusUpdate");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var activationStatusUpdateNotice = new FWManualActivationStatusUpdateNotice
            {
                ServiceId = 123456,
                EventType = FiberServiceEventType.ActivationAccepted,
                ActivationAppointmentDate = null
            };

            // Call WebAPi
            var apiResponse = Controller.PostManualActivationStatusUpdate(activationStatusUpdateNotice);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_PostManualActivationSuccess_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostManualActivationSuccess");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var activationSuccessNotice = new FWManualActivationSuccessNotice
            {
                ServiceId = 123456,
                ResourceId = "ResourceId",
                CosCode = "Cos",
                RouterId = "RouterId",
                E2eId = "E2eId",
                ActivationDate = DateTime.Now
            };

            // Call WebAPi
            var apiResponse = Controller.PostManualActivationSuccess(activationSuccessNotice);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}
