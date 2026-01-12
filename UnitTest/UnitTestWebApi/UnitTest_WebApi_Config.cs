using System.Net.Http;
using Aruba.Workflow.WebApi.Controllers.Config;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_Config : UnitTest_WebApi_Base<ConfigController>
    {
        [TestMethod]
        public void Test_GetValidationRules_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetValidationRules");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // Call WebAPi
            var apiResponse = Controller.GetValidationRules(true);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}