using Aruba.WebApi.Connectivity.Controllers.FiberServiceMonitoring;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net.Http;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_FiberServiceMonitoring : UnitTest_WebApi_Base<FiberServiceMonitoringController>
    {
        [TestMethod]
        public void Test_GetAcdcStatus_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetAcdcStatus");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            int serviceId = 2229872;

            // Call WebAPi
            var apiResponse = Controller.GetAcdcStatus(serviceId);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetAcsStatus_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetAcsStatus");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            int serviceId = 2158224;

            // Call WebAPi
            var apiResponse = Controller.GetAcsStatus(serviceId);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetRadiusStatus_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetRadiusStatus");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            int serviceId = 2158224;

            // Call WebAPi
            var apiResponse = Controller.GetRadiusStatus(serviceId);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetIpAddressInfo_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetIpAddressInfo");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            int serviceId = 2220005;

            // Call WebAPi
            var apiResponse = Controller.GetIpAddressInfo(serviceId);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetRadiusEvents_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetRadiusEvents");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new Aruba.Business.DTO.GetRadiusEventsParameters
            {
                PageSize = 10,
                CurrentPage = 1,
                CallingStationId = ""
            };

            // Call WebAPi
            var apiResponse = Controller.GetRadiusEvents(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetRadiusUserInfo_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetRadiusUserInfo");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            int serviceId = 2158224;
            //int serviceId = 2214113;
            //int serviceId = 2219906;

            // Call WebAPi
            var apiResponse = Controller.GetRadiusUserInfo(serviceId);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}