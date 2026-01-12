using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net.Http;
using Aruba.WebApi.Hosting.Controllers.DomainController;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_Domain : UnitTest_WebApi_Base<DomainController>
    {
        [TestMethod]
        public void GetDomainAvailability_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetDomainAvailability");

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest();

            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.GetDomainAvailability("aruba.com");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}