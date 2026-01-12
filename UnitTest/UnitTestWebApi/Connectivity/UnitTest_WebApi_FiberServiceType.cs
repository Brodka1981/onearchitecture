using Aruba.WebApi.Connectivity.Controllers.Sales;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net.Http;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_FiberServiceType : UnitTest_WebApi_Base<FiberServiceTypeController>
    {
        [TestMethod]
        public void Test_GetChangeLog_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetChangeLog");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            int serviceId = 123456;

            // Call WebAPi
            var apiResponse = Controller.GetChangeLog(serviceId);

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}