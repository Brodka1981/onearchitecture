using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.WebApi.Connectivity.Controllers.Radius;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Net.Http;
using DTO = Aruba.Business.DTO;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_Radius : UnitTest_WebApi_Base<RadiusController>
    {
        [TestMethod]
        public void Test_SynchronizeFreeAdslPassword_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "SynchronizeFreeAdslPassword");

            DefaultUserAuthData.Login = "admin-intranet@aruba.it";
            DefaultUserAuthData.Password = "123Aruba";
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            var freeAdslRequest = new ChangeFreeAdslPasswordRequest
            {
                CompanyId = 1,
                Login = "10766666@aruba.it"
            };

            // Call WebAPi
            var apiResponse = Controller.SynchronizeFreeAdslPassword(freeAdslRequest);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}