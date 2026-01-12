using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net.Http;
using Aruba.Workflow.WebApi.Controllers.Geography;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_Geographica : UnitTest_WebApi_Base<GeographyController>
    {
        [TestMethod]
        public void GetGeographies_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCountries");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.GetCountries("IT,PL", true);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void Geographies_GetAllCountries_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetCountries");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();
            
            // Call WebAPi
            var apiResponse = Controller.GetCountries("", false);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
            Assert.IsTrue(apiResponse.Body.Length > 0);
        }
    }
}
