using System.Net.Http;
using Aruba.Business.DTO;
using Aruba.WebApi.DcService.Controllers.Housing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_Housing : UnitTest_WebApi_Base<HousingController>
    {
        [TestMethod]
        public void TestGetHousingServers_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "GetServers");

            DefaultUserAuthData.Login = "24884@aruba.it";

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthDataWebSolOperator);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.GetServers();
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void TestGetHousingServersWithPaging_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "GetServers");

            DefaultUserAuthData.Login = "1301666@aruba.it";

            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Prepare data
            int? numberOfPage = 1;
            int? pageSize = 2;

            // Validate parameter
            //var apiResponseValidate = ValidateParameter(apiRequest.Body);
            //Assert.IsTrue(apiResponseValidate.Success, "Web api validation error: {0} - ({1})", apiResponseValidate.ResultMessage, apiResponseValidate.GetValidationResultSummaryInfoDetails());

            // Call WebAPi
            var apiResponse = Controller.GetServers(null, numberOfPage, pageSize);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void TestGetServerDetails_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "GetServerDetails");
            DefaultUserAuthData.Login = "10769335@aruba.it";// "13156802@aruba.it";
            DefaultUserAuthData.Password = "Password1_"; //"12345678Ab.";
            // Authenticate login & get token
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi 
            var apiResponse = Controller.GetServerDetails(4185); //6492
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }

        [TestMethod]
        public void TestRebootServer_OK()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "RebootServer");

            // Authenticate login & get token
            DefaultUserAuthData.Login = "10763433@aruba.it";
            DefaultUserAuthData.Password = "123aruba";
            var respAuth = Authenticate(DefaultUserAuthData);
            Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPI
            var apiResponse = Controller.RebootServer(new RebootServerInfo() { ServerId = 4129, CheckOnly = true });
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}