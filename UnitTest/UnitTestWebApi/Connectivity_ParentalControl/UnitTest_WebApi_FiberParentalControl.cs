using Aruba.Business.DTO;
using Aruba.WebApi.Connectivity.Controllers.ParentalControl;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Net.Http;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_FiberParentalControl : UnitTest_WebApi_Base<ParentalControlController>
    {
        [TestMethod]
        public void Test_GetCurrentSetting_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCurrentSetting");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            int serviceId = 2216319;

            // Call WebAPi
            var apiResponse = Controller.GetCurrentSetting(serviceId);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetSettingHistory_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSettingHistory");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new FiberServiceParentalControlSettingHistoryParameters
            {
                ServiceId = 2216319,
                SettingIdLowerThan = 31,
                ResultsLimit = 5
            };

            // Call WebAPi
            var apiResponse = Controller.GetSettingHistory(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_UpdateSetting_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "UpdateSetting");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var request = new UpdateFiberParentalControlSettingRequest
            {
                ServiceId = 2216319,
                FilterIds = new List<int>()
            };

            // Call WebAPi
            var apiResponse = Controller.UpdateSetting(request);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}