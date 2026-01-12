////////using System.Net.Http;
////////using Aruba.WebApi.Hosting.Controllers.DnsController;
////////using Microsoft.VisualStudio.TestTools.UnitTesting;

////////namespace UnitTestWebApi
////////{
////////    [TestClass]
////////    public class UnitTest_WebApi_Dns : UnitTest_WebApi_Base<DnsController>
////////    {
////////        [TestMethod]
////////        public void GetAuthoritativeDns_OK()
////////        {
////////            // Configure controller
////////            ConfigureController(HttpMethod.Get, "GetAuthoritativeDns");

////////            // Authenticate login & get token
////////            var respAuth = Authenticate(DefaultUserAuthData);
////////            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

////////            // Prepare ApiRequest
////////            var apiRequest = GetDefaultApiRequest();

////////            // Validate parameter
////////            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
////////            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

////////            // Call WebAPi
////////            var apiResponse = Controller.GetAuthoritativeDns(4, 1);
////////            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
////////        }

////////        [TestMethod]
////////        public void GetAuthoritativeDns_NullBrandId_OK()
////////        {
////////            // Configure controller
////////            ConfigureController(HttpMethod.Get, "GetAuthoritativeDns");

////////            // Authenticate login & get token
////////            var respAuth = Authenticate(DefaultUserAuthData);
////////            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

////////            // Prepare ApiRequest
////////            var apiRequest = GetDefaultApiRequest();

////////            // Validate parameter
////////            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
////////            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

////////            // Call WebAPi
////////            var apiResponse = Controller.GetAuthoritativeDns(4, null);
////////            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
////////        }

////////        [TestMethod]
////////        public void GetAuthoritativeDns_BrandIdNotMatchCompanyId_KO()
////////        {
////////            // Configure controller
////////            ConfigureController(HttpMethod.Get, "GetAuthoritativeDns");

////////            // Authenticate login & get token
////////            var respAuth = Authenticate(DefaultUserAuthData);
////////            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

////////            // Prepare ApiRequest
////////            var apiRequest = GetDefaultApiRequest();

////////            // Validate parameter
////////            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
////////            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

////////            // Call WebAPi
////////            var apiResponse = Controller.GetAuthoritativeDns(44, 1);
////////            Assert.IsFalse(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
////////        }
////////    }
////////}
