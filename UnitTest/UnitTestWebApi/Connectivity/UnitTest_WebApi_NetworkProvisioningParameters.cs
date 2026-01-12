using Aruba.WebApi.Connectivity.Controllers.NetworkProvisioningParameters;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net.Http;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_NetworkProvisioningParameters : UnitTest_WebApi_Base<NetworkProvisioningParametersController>
    {
        [TestMethod]
        public void Test_GetKits_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetKits");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetKits();

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Test_GetProfiles_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetProfiles");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetProfiles();

            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}
