using Aruba.Workflow.WebApi.Controllers.Brand;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net.Http;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_Brand : UnitTest_WebApi_Base<BrandController>
    {
        [TestMethod]
        public void GET_BRANDS_WEBSOL_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetBrands");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthDataWebSol);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // Call WebAPi
            var apiResponse = Controller.GetBrands("9NET");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}
